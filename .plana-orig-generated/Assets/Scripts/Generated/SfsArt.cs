using TMPro;
using UnityEngine;

/// <summary>
/// Every drawn asset of the game, held by serialized reference on the always-active app
/// root. Unity stores an asset reference as a GUID, so these bindings survive every
/// renaming pass - which is exactly why nothing in this project looks an image up by name
/// or by path.
///
/// The ONLY serialized references here are ASSETS. A reference to another MonoBehaviour
/// would be stored as a scene fileID, and a pass that reshapes that class can orphan the
/// binding so the field silently resolves to null; every script that needs another script
/// reaches it through its Instance instead.
///
/// The art budget is the fixed drawing contract and nothing else exists: two backdrops, one
/// abstract mark, two navigation glyphs, the five drawn sweets and two key faces. Every
/// plate, chip, rim, ring, tray cell, meter, star and card in this garden is cut from the
/// ENGINE nine-slice instead - the one surface that takes this palette cleanly and the one
/// that can never go missing.
/// </summary>
public sealed class SfsArt : MonoBehaviour
{
    [SerializeField] private Sprite _bgMain;

    [SerializeField] private Sprite _bgGame;

    [SerializeField] private Sprite _logo;

    [SerializeField] private Sprite _iconHome;

    [SerializeField] private Sprite _iconPause;

    [SerializeField] private Sprite _sprite1;

    [SerializeField] private Sprite _sprite2;

    [SerializeField] private Sprite _sprite3;

    [SerializeField] private Sprite _sprite4;

    [SerializeField] private Sprite _sprite5;

    [SerializeField] private Sprite _keyRect;

    [SerializeField] private Sprite _keyRound;

    [SerializeField] private Sprite _slice;

    [SerializeField] private TMP_FontAsset _font;

    public static SfsArt Instance { get; private set; }

    /// <summary>The garden mark: three candy drops in a trefoil with a leaf. It carries no
    /// letters, here or anywhere - the name of this app exists only in the project
    /// settings.</summary>
    public Sprite Logo { get { return this._logo; } }

    /// <summary>A candy cottage seen head on. Symmetric, so it is never mirrored.</summary>
    public Sprite IconHome { get { return this._iconHome; } }

    /// <summary>Two candy sticks forming a pause mark. Symmetric, never mirrored.</summary>
    public Sprite IconPause { get { return this._iconPause; } }

    /// <summary>The drawn rectangular key face. Keys draw it through its own nine-slice
    /// border so its painted rim keeps its size at any width.</summary>
    public Sprite KeyFace { get { return this._keyRect; } }

    /// <summary>The drawn round key face, worn by the header pills of the board.</summary>
    public Sprite RoundFace { get { return this._keyRound; } }

    /// <summary>The engine nine-slice every plate, chip, cell and ring is cut from. A
    /// built-in sprite can never go missing, and its corner radius is a number rather than
    /// a drawing, which is what lets one kit carry the whole app.</summary>
    public Sprite Slice { get { return this._slice; } }

    public TMP_FontAsset Font { get { return this._font; } }

    /// <summary>
    /// One drawn sweet. All five are front on and symmetric, so no sweet is ever mirrored
    /// or rotated: the suits are told apart by shape AND by their own accent colour, and a
    /// flipped sweet would read as a sixth suit that does not exist.
    /// </summary>
    public Sprite Suit(int index)
    {
        if (index <= 0)
        {
            return this._sprite1;
        }

        if (index == 1)
        {
            return this._sprite2;
        }

        if (index == 2)
        {
            return this._sprite3;
        }

        if (index == 3)
        {
            return this._sprite4;
        }

        return this._sprite5;
    }

    /// <summary>The garden one step closer, behind the tray.</summary>
    public Sprite BgGame { get { return this.Backdrop(this._bgGame, this._bgMain); } }

    /// <summary>The garden terrace, behind the hub and every sheet.</summary>
    public Sprite BgMain { get { return this.Backdrop(this._bgMain, this._bgGame); } }

    /// <summary>
    /// A picture is only worth stretching across a screen if it was really drawn as one.
    /// Only one backdrop is on the fixed art contract, so the other can come back from the
    /// spare-art stage a couple of hundred pixels wide; spread over 2400 units that is a
    /// blurry smear, and no gate catches it. Below the floor the picture is refused here
    /// and the real backdrop is used instead, so the worst case is the same garden twice
    /// under two different washes rather than a broken screen.
    /// </summary>
    private Sprite Backdrop(Sprite wanted, Sprite spare)
    {
        if (this.WideEnough(wanted))
        {
            return wanted;
        }

        if (this.WideEnough(spare))
        {
            return spare;
        }

        return null;
    }

    private bool WideEnough(Sprite sprite)
    {
        if (sprite == null || sprite.texture == null)
        {
            return false;
        }

        return sprite.texture.width >= SfsConfig.BackdropFloorPx;
    }

    private void OnEnable()
    {
        this.BindInstance();
    }

    private void OnDisable()
    {
        this.DropInstance();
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
}
