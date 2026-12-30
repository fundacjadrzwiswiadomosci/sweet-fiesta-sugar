using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The one and only input path of this app.
///
/// The template EventSystem carries an input module bound to an actions asset this project
/// never ships a copy of, so nothing may depend on a uGUI pointer event arriving at all.
/// This component reads the pointer device of the Input System directly and hit-tests the
/// registered rects itself; every graphic is built with raycastTarget off so the
/// EventSystem can never deliver a second, competing event.
///
/// THE CAMERA IS NOT OPTIONAL. RectangleContainsScreenPoint wants a null camera for an
/// Overlay canvas and the real one for a ScreenSpace-Camera canvas; pass the wrong one and
/// it answers false for every rect on screen, which looks exactly like an app whose
/// buttons were never wired - no error, no warning, nothing happening anywhere. HitCamera
/// branches on the render mode so the answer is right either way.
///
/// Layers give modality for free: while a card is open its keys register on a higher layer
/// and everything underneath becomes unreachable - no blocking backdrop to remember, and no
/// "is a card open" flag for some path to forget to clear. The layer comparison is scoped
/// to the targets that CONTAIN the point, so a tray registered above the panel can never
/// make the panel's own keys unreachable.
///
/// A DRAG IS A SWAP. A press that travels far enough before it is released is reported to
/// the listener as a drag from one rect to another, which is what lets the board accept the
/// flick every match-three player tries first as well as the two taps the hint describes.
/// </summary>
public sealed class SfsPointerRouter : MonoBehaviour
{
    private static float PressScale { get; } = 0.94f;

    /// <summary>How far a press has to travel, as a share of the screen's short side,
    /// before it is a drag rather than a tap.</summary>
    private static float DragShare { get; } = 0.035f;

    // A rect this large is a backdrop or the whole tray, not a key: scaling it under the
    // finger visibly squashes the screen.
    private static float FeedbackMaxWidthShare { get; } = 0.72f;

    private static float FeedbackMaxHeightShare { get; } = 0.4f;

    [SerializeField] private Canvas _canvas;

    private readonly List<RectTransform> _rects = new List<RectTransform>();

    private readonly List<Button> _buttons = new List<Button>();

    private readonly List<int> _layers = new List<int>();

    private readonly List<bool> _feedback = new List<bool>();

    private int _pressedIndex = -1;

    private Vector2 _pressedAt;

    public static SfsPointerRouter Instance { get; private set; }

    /// <summary>Raised on every press that reaches the router, whether or not it landed on
    /// a key. The board uses it to stand its idle gardener down: a player who is tapping is
    /// a player who has not walked away.</summary>
    public System.Action OnAnyPress { get; set; }

    /// <summary>Raised when a press is released on a DIFFERENT registered rect from the one
    /// it started on. The board reads it as a swap between those two cells.</summary>
    public System.Action<RectTransform, RectTransform> OnDrag { get; set; }

    private void OnEnable()
    {
        this.BindInstance();
    }

    private void OnDisable()
    {
        this.DropInstance();
        this.ReleaseAll();
    }

    private void Update()
    {
        this.PruneDead();
        this.TickPointer();
    }

    private void BindInstance()
    {
        Instance = this;
    }

    private void DropInstance()
    {
        if (ReferenceEquals(Instance, this))
        {
            Instance = null;
        }
    }

    /// <summary>
    /// The camera a screen point has to be interpreted through. An OVERLAY canvas wants a
    /// null camera and a ScreenSpace-Camera canvas wants the real one.
    /// </summary>
    private Camera HitCamera()
    {
        Canvas canvas = this.ResolveCanvas();
        if (canvas == null)
        {
            return null;
        }

        if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
        {
            return null;
        }

        return canvas.worldCamera;
    }

    /// <summary>The canvas is wired in the scene; the walk up the parents is the backstop
    /// for a build where that binding was reshaped.</summary>
    private Canvas ResolveCanvas()
    {
        if (this._canvas == null)
        {
            this._canvas = this.GetComponentInParent<Canvas>();
        }

        return this._canvas;
    }

    /// <summary>Registration is the only way a control becomes clickable, so it lives
    /// inside the widget calls: a key a view forgot to register would look perfect in a
    /// screenshot and do nothing at all.</summary>
    public void Register(RectTransform rect, Button button, int layer)
    {
        if (rect == null || button == null)
        {
            return;
        }

        this.Unregister(rect);
        this._rects.Add(rect);
        this._buttons.Add(button);
        this._layers.Add(layer);
        this._feedback.Add(this.WantsFeedback(rect));
    }

    public void Unregister(RectTransform rect)
    {
        int at = this._rects.IndexOf(rect);
        if (at < 0)
        {
            return;
        }

        this.RemoveAt(at);
    }

    public void UnregisterUnder(Transform root)
    {
        if (root == null)
        {
            return;
        }

        for (int i = this._rects.Count - 1; i >= 0; i--)
        {
            RectTransform rect = this._rects[i];
            if (rect == null || rect.IsChildOf(root))
            {
                this.RemoveAt(i);
            }
        }
    }

    private bool WantsFeedback(RectTransform rect)
    {
        Vector2 size = rect.rect.size;
        float width = SfsConfig.CanvasWidth;
        float height = SfsConfig.CanvasHeight;
        Canvas canvas = this.ResolveCanvas();
        if (canvas != null)
        {
            RectTransform canvasRect = canvas.transform as RectTransform;
            if (canvasRect != null && canvasRect.rect.width > 1f)
            {
                width = canvasRect.rect.width;
                height = canvasRect.rect.height;
            }
        }

        bool tooWide = size.x > width * FeedbackMaxWidthShare;
        bool tooTall = size.y > height * FeedbackMaxHeightShare;
        return !tooWide && !tooTall;
    }

    private void PruneDead()
    {
        for (int i = this._rects.Count - 1; i >= 0; i--)
        {
            if (this._rects[i] == null || this._buttons[i] == null)
            {
                this.RemoveAt(i);
            }
        }
    }

    private void RemoveAt(int index)
    {
        this.ReleaseVisual(index);
        this._rects.RemoveAt(index);
        this._buttons.RemoveAt(index);
        this._layers.RemoveAt(index);
        this._feedback.RemoveAt(index);
        this._pressedIndex = -1;
    }

    private void TickPointer()
    {
        UnityEngine.InputSystem.Pointer device = UnityEngine.InputSystem.Pointer.current;
        if (device == null)
        {
            return;
        }

        Vector2 position = device.position.ReadValue();
        if (device.press.wasPressedThisFrame)
        {
            this.BeginPress(position);
        }

        if (device.press.wasReleasedThisFrame)
        {
            this.EndPress(position);
        }
    }

    private void BeginPress(Vector2 position)
    {
        this.ReleaseAll();
        this.RaisePress();
        int hit = this.Pick(position);
        this._pressedIndex = hit;
        this._pressedAt = position;
        if (hit < 0)
        {
            return;
        }

        this.PressVisual(hit);
    }

    private void RaisePress()
    {
        System.Action handler = this.OnAnyPress;
        if (handler == null)
        {
            return;
        }

        handler();
    }

    private void EndPress(Vector2 position)
    {
        int pressed = this._pressedIndex;
        this.ReleaseAll();
        this._pressedIndex = -1;
        if (pressed < 0 || pressed >= this._rects.Count)
        {
            return;
        }

        int hit = this.Pick(position);
        if (hit == pressed)
        {
            this.Fire(pressed);
            return;
        }

        this.MaybeDrag(pressed, hit, position);
    }

    /// <summary>A press released somewhere else is a drag when it travelled far enough and
    /// landed on another registered rect of the SAME layer. Anything shorter is a slip and
    /// is ignored, so a shaky tap never becomes a swap the player did not mean.</summary>
    private void MaybeDrag(int from, int to, Vector2 position)
    {
        System.Action<RectTransform, RectTransform> handler = this.OnDrag;
        if (handler == null || to < 0)
        {
            return;
        }

        if (this._layers[to] != this._layers[from])
        {
            return;
        }

        float travel = (position - this._pressedAt).magnitude;
        float shortSide = Mathf.Min(Screen.width, Screen.height);
        if (travel < shortSide * DragShare)
        {
            return;
        }

        handler(this._rects[from], this._rects[to]);
    }

    private void Fire(int index)
    {
        Button button = this._buttons[index];
        if (button == null || !button.interactable || !button.isActiveAndEnabled)
        {
            return;
        }

        button.onClick.Invoke();
    }

    /// <summary>
    /// Highest live layer UNDER THE POINT wins, which is modality; then the NEWEST
    /// registration, because a later sibling is drawn on top of an earlier one.
    ///
    /// Scoping the layer comparison to the targets that actually contain the point is the
    /// whole trick. Taking the highest layer registered ANYWHERE would make every key on
    /// the panel dead for as long as one card target existed, and nothing would report it:
    /// the taps land, nothing happens, and only the capture's unstick lines hint at it. A
    /// card that wants the screen registers a full-screen catcher of its own on the card
    /// layer, so every point is covered at that layer while it is open.
    /// </summary>
    private int Pick(Vector2 position)
    {
        Camera camera = this.HitCamera();
        int topLayer = int.MinValue;
        for (int i = 0; i < this._rects.Count; i++)
        {
            if (!this.IsLive(i) || this._layers[i] <= topLayer)
            {
                continue;
            }

            if (RectTransformUtility.RectangleContainsScreenPoint(this._rects[i], position, camera))
            {
                topLayer = this._layers[i];
            }
        }

        if (topLayer == int.MinValue)
        {
            return -1;
        }

        for (int i = this._rects.Count - 1; i >= 0; i--)
        {
            if (!this.IsLive(i) || this._layers[i] != topLayer)
            {
                continue;
            }

            if (RectTransformUtility.RectangleContainsScreenPoint(this._rects[i], position, camera))
            {
                return i;
            }
        }

        return -1;
    }

    private bool IsLive(int index)
    {
        RectTransform rect = this._rects[index];
        Button button = this._buttons[index];
        if (rect == null || button == null)
        {
            return false;
        }

        return rect.gameObject.activeInHierarchy && button.interactable && button.isActiveAndEnabled;
    }

    private void PressVisual(int index)
    {
        if (!this._feedback[index])
        {
            return;
        }

        RectTransform rect = this._rects[index];
        if (rect == null)
        {
            return;
        }

        rect.localScale = Vector3.one * PressScale;
    }

    private void ReleaseVisual(int index)
    {
        RectTransform rect = this._rects[index];
        if (rect == null)
        {
            return;
        }

        rect.localScale = Vector3.one;
    }

    private void ReleaseAll()
    {
        for (int i = 0; i < this._rects.Count; i++)
        {
            this.ReleaseVisual(i);
        }
    }
}
