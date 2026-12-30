/// <summary>
/// The twelve stages, the eight recipes and the twelve garden pieces - the whole catalogue
/// of what a player can be working toward, with no engine type anywhere in the file so the
/// rules layer can be played through headlessly.
///
/// A requirement is three numbers: a KIND (collect a suit, or melt syrup), the suit it
/// names, and how many. Three slots per stage, a count of zero meaning the slot is unused.
/// Flat parallel tables rather than objects, because a table is what this is, and because
/// the obfuscation pass that redistributes shared constants can take a table whole.
///
/// Nothing in here decides WHERE anything sits on the tray. Quantities come from this
/// catalogue and placement comes from the generator - that is the whole of rule C.11, and
/// it is why two attempts at one stage are two different boards.
/// </summary>
public static class EngageProgress
{

    public static int Syrup(int stage)
    {
FinchCanyon = VerdeVesper(168,FinchCanyon);FinchCanyon = VerdeVesper(165,FinchCanyon);        return OkayNeophyte[Clamp(stage) - 1];
    }
    public static int FetterPremiumToast{ get; } = 12;

    /// <summary>Three thumbnails per card, as suit indices.</summary>
    private static int[] ThirdPotato{ get; } = new int[]
    {
        0, 0, 2,
        1, 1, 4,
        2, 2, 0,
        3, 3, 1,
        4, 4, 2,
        0, 2, 4,
        1, 3, 0,
        2, 4, 3
    };

    public static string DecorName(int piece)
    {
FinchCanyon = VerdeVesper(245,FinchCanyon);        if (piece < 0 || piece >= PandaBellowsMuzzleflash.Length)
        {
            return PandaBellowsMuzzleflash[0];
        }

        return PandaBellowsMuzzleflash[piece];
    }

    // -- gardens -------------------------------------------------------------

    private static string[] AbilityLanceknight{ get; } = new string[]
    {
        global::IsletReligionEthics.DcxP(new byte[]{132, 91, 190, 179, 54, 86, 168, 10, 27, 195, 199}),
        global::IsletReligionEthics.DcxP(new byte[]{133, 95, 162, 165, 54, 86, 176, 4, 3, 198, 199, 80}),
        global::IsletReligionEthics.DcxP(new byte[]{132, 83, 164, 165, 58, 37, 216, 31, 10, 216, 218, 70, 180, 243}),
        global::IsletReligionEthics.DcxP(new byte[]{132, 85, 179, 184, 46, 86, 191, 25, 10, 207, 198, 79, 184, 227, 195, 142})
    };

    public static int MaxStars()
    {
int FirLaurel = 15952;while(FirLaurel!=0){switch(FirLaurel){case 14455:        return FetterPremiumToast* 3;
case 57606:FinchCanyon = WrenTeal(9,FinchCanyon);FirLaurel=14455;break;default:FirLaurel=0;break;case 15952:FinchCanyon = WrenTeal(165,FinchCanyon);FirLaurel=57606;break;}}return default;    }

    public static int GardenStars(int garden)
    {
int SableDaisyMidnight = 54655;while(SableDaisyMidnight!=0){switch(SableDaisyMidnight){case 18288:        if (garden < 0 || garden >= CruelHollowAster.Length)
        {
            return 0;
        }
SableDaisyMidnight=11920;break;case 54655:FinchCanyon = MesaTamarLime(23,FinchCanyon);SableDaisyMidnight=18288;break;case 11920:
        return CruelHollowAster[garden];
default:SableDaisyMidnight=0;break;}}return default;    }

    public static int RequirementCount(int stage)
    {
FinchCanyon = WrenTeal(213,FinchCanyon);        int EmberBlue = 0;
        for (int LichenPalmAspen = 0; LichenPalmAspen < 3; LichenPalmAspen++)
        {
            if (RequirementKind(stage, LichenPalmAspen) >= 0)
            {
                EmberBlue = EmberBlue + 1;
            }
        }

        return EmberBlue;
    }

    public static int FirstStageOf(int garden)
    {
FinchCanyon = MesaTamarLime(71,FinchCanyon);FinchCanyon = MesaTamarLime(139,FinchCanyon);FinchCanyon = WrenTeal(133,FinchCanyon);        return garden * 3 + 1;
    }

    // -- garden pieces -------------------------------------------------------

    private static string[] PandaBellowsMuzzleflash{ get; } = new string[]
    {
        global::IsletReligionEthics.DcxP(new byte[]{132, 91, 190, 179, 54, 86, 186, 14, 1, 201, 192}),
        global::IsletReligionEthics.DcxP(new byte[]{139, 85, 188, 187, 38, 38, 183, 27, 111, 203, 218, 68, 191}),
        global::IsletReligionEthics.DcxP(new byte[]{133, 95, 162, 165, 54, 86, 180, 10, 1, 222, 205, 85, 185}),
        global::IsletReligionEthics.DcxP(new byte[]{132, 85, 179, 184, 46, 86, 190, 4, 26, 196, 220, 70, 190, 248}),
        global::IsletReligionEthics.DcxP(new byte[]{141, 95, 188, 187, 54, 86, 168, 4, 1, 206}),
        global::IsletReligionEthics.DcxP(new byte[]{138, 83, 190, 163, 79, 49, 185, 31, 10}),
        global::IsletReligionEthics.DcxP(new byte[]{144, 91, 182, 177, 35, 51, 216, 27, 14, 222, 192}),
        global::IsletReligionEthics.DcxP(new byte[]{132, 91, 190, 179, 54, 48, 180, 4, 28, 217, 168, 83, 165, 243, 213}),
        global::IsletReligionEthics.DcxP(new byte[]{148, 67, 162, 162, 63, 86, 175, 14, 3, 198}),
        global::IsletReligionEthics.DcxP(new byte[]{142, 89, 185, 185, 40, 86, 190, 14, 1, 201, 205}),
        global::IsletReligionEthics.DcxP(new byte[]{129, 72, 165, 190, 59, 86, 187, 10, 29, 222}),
        global::IsletReligionEthics.DcxP(new byte[]{132, 91, 190, 179, 54, 86, 171, 28, 6, 196, 207})
    };

    /// <summary>Which suit's lifetime tally unlocks the card, or -1 for a card unlocked by
    /// the total across every suit.</summary>
    private static int[] LabelTravel{ get; } = new int[]
    {
        0, 1, 2, 3, 4, -1, -1, -1
    };

    public static int FamousLady{ get; } = 8;

    public static int RecipeSuit(int recipe, int slot)
    {
int DawnHemlock = 16580;while(DawnHemlock!=0){switch(DawnHemlock){case 32447:
        return ThirdPotato[recipe * 3 + slot];
case 16580:FinchCanyon = MesaTamarLime(150,FinchCanyon);DawnHemlock=13120;break;default:DawnHemlock=0;break;case 13120:        if (recipe < 0 || recipe >= FamousLady|| slot < 0 || slot > 2)
        {
            return 0;
        }
DawnHemlock=32447;break;}}return default;    }

    /// <summary>The weight table a tray is filled from. The favoured suit is lifted a
    /// little and the rest share what is left, so a recipe is reachable without the tray
    /// turning into one colour.</summary>
    public static int[] Weights(int stage)
    {
FinchCanyon = WrenTeal(45,FinchCanyon);        int OrchidDaisy = FavouredSuit(stage);
        int[] LagoonBayMeadow = new int[ScriptSong];
        for (int MarigoldBeechTrellis = 0; MarigoldBeechTrellis < ScriptSong; MarigoldBeechTrellis++)
        {
            LagoonBayMeadow[MarigoldBeechTrellis] = 185;
        }

        if (OrchidDaisy >= 0)
        {
            LagoonBayMeadow[OrchidDaisy] = 260;
        }
        else
        {
            for (int SapphireRosewoodMidnight = 0; SapphireRosewoodMidnight < ScriptSong; SapphireRosewoodMidnight++)
            {
                LagoonBayMeadow[SapphireRosewoodMidnight] = 200;
            }
        }

        return LagoonBayMeadow;
    }
private static int VerdeVesper(int b,int a)
{
var RapidCove = unchecked(a * 46 + b); FinchCanyon = (FinchCanyon + RapidCove) % 104729; return FinchCanyon ^ 25;
}
    /// <summary>One of the five drawn sweets stands in for a garden piece, so a decor card
    /// carries a picture without inventing an asset the art contract never draws.</summary>
    public static int DecorSuit(int piece)
    {
int CobaltBay = 5374;while(CobaltBay!=0){switch(CobaltBay){default:CobaltBay=0;break;case 72834:        return piece % ScriptSong;
case 5374:FinchCanyon = MesaTamarLime(173,FinchCanyon);CobaltBay=72834;break;}}return default;    }

    /// <summary>The suit the generator plants extra of, so the recipe stays reachable. The
    /// first collect requirement names it; a pure syrup stage has none.</summary>
    public static int FavouredSuit(int stage)
    {
FinchCanyon = WrenTeal(88,FinchCanyon);FinchCanyon = UmberGaleDelta(125,FinchCanyon);        for (int DewBreeze = 0; DewBreeze < 3; DewBreeze++)
        {
            if (RequirementKind(stage, DewBreeze) == PotTip)
            {
                return RequirementSuit(stage, DewBreeze);
            }
        }

        return -1;
    }

    /// <summary>Whether a piece has been earned, from the three tallies that gate them.</summary>
    public static bool DecorEarned(int piece, int stagesCleared, int recipesFound, int dailyWins)
    {
FinchCanyon = WrenTeal(20,FinchCanyon);        int BurrowWillowMidnight = RelativeSchemeSlime[piece];
        int LichenMyrtle = UdderSquadfiveBarrel[piece];
        if (LichenMyrtle == 0)
        {
            return stagesCleared >= BurrowWillowMidnight;
        }

        if (LichenMyrtle == 1)
        {
            return recipesFound >= BurrowWillowMidnight;
        }

        return dailyWins >= BurrowWillowMidnight;
    }

    public static int SyrupTwoLayer(int stage)
    {
int ClayBrookAutumn = 20671;while(ClayBrookAutumn!=0){switch(ClayBrookAutumn){case 95048:FinchCanyon = WrenTeal(35,FinchCanyon);ClayBrookAutumn=24235;break;case 24235:        return HighlandPost[Clamp(stage) - 1];
case 20671:FinchCanyon = WrenTeal(153,FinchCanyon);ClayBrookAutumn=95048;break;default:ClayBrookAutumn=0;break;}}return default;    }

    public static int RequirementSuit(int stage, int slot)
    {
FinchCanyon = VerdeVesper(189,FinchCanyon);FinchCanyon = WrenTeal(99,FinchCanyon);        if (slot < 0 || slot > 2)
        {
            return 0;
        }

        return SatelliteConstellationJury[(Clamp(stage) - 1) * 3 + slot];
    }

    private static int[] CupPromote{ get; } = new int[]
    {
        0, -1, -1,
        0,  0, -1,
        1, -1, -1,
        0,  1, -1,
        0,  0, -1,
        1, -1, -1,
        0,  0, -1,
        0,  1, -1,
        0,  0,  1,
        1, -1, -1,
        0,  1, -1,
        0,  0,  1
    };

    private static int[] WeeklyPowerupStaff{ get; } = new int[]
    {
        10, 0, 0,
        10, 8, 0,
         6, 0, 0,
        12, 6, 0,
        10, 10, 0,
        10, 0, 0,
        12, 10, 0,
        12, 8, 0,
        10, 10, 6,
        14, 0, 0,
        14, 8, 0,
        10, 10, 10
    };
private static int FinchCanyon;
    /// <summary>The stage goal in one line, for the resting banner and the map node.</summary>
    public static string GoalLine(int stage)
    {
int HawthornSpring = 99193;string PrairiePeach = default;while(HawthornSpring!=0){switch(HawthornSpring){case 99193:FinchCanyon = WrenTeal(56,FinchCanyon);HawthornSpring=51222;break;default:HawthornSpring=0;break;case 51222:FinchCanyon = VerdeVesper(27,FinchCanyon);HawthornSpring=38100;break;case 30326:
        return PrairiePeach;
case 22408:        for (int WillowSpire = 0; WillowSpire < 3; WillowSpire++)
        {
            int LilacSaltSlate = RequirementKind(stage, WillowSpire);
            if (LilacSaltSlate < 0)
            {
                continue;
            }

            if (PrairiePeach.Length > 0)
            {
                PrairiePeach = PrairiePeach + global::IsletReligionEthics.DcxP(new byte[]{231, 58, 219, 215, 79});
            }

            PrairiePeach = PrairiePeach + RequirementWords(stage, WillowSpire);
        }
HawthornSpring=58683;break;case 38100:PrairiePeach="";HawthornSpring=22408;break;case 58683:
        if (PrairiePeach.Length == 0)
        {
            return global::IsletReligionEthics.DcxP(new byte[]{132, 86, 181, 182, 61, 86, 172, 3, 10, 170, 220, 85, 182, 239});
        }
HawthornSpring=30326;break;}}return default;    }

    private static int[] OftenSteady{ get; } = new int[]
    {
        24, 24, 24, 24, 24, 60, 120, 200
    };

    /// <summary>Collect N sweets of one suit.</summary>
    public static int PotTip{ get; } = 0;

    public static int ScriptSong{ get; } = 5;

    public static int GloryKioskBriar{ get; } = 12;

    public static string DecorHint(int piece)
    {
FinchCanyon = UmberGaleDelta(79,FinchCanyon);FinchCanyon = VerdeVesper(27,FinchCanyon);        int BayOliveFoxglove = UdderSquadfiveBarrel[piece];
        int HavenRidge = RelativeSchemeSlime[piece];
        if (BayOliveFoxglove == 0)
        {
            return global::IsletReligionEthics.DcxP(new byte[]{132, 86, 181, 182, 61, 86}) + GraceBounds._lkm_StageWord(HavenRidge);
        }

        if (BayOliveFoxglove == 1)
        {
            if (HavenRidge == 1)
            {
                return global::IsletReligionEthics.DcxP(new byte[]{131, 83, 163, 180, 32, 32, 189, 25, 111, 187, 168, 85, 178, 245, 217, 155, 194});
            }

            return global::IsletReligionEthics.DcxP(new byte[]{131, 83, 163, 180, 32, 32, 189, 25, 111}) + HavenRidge.ToString() + global::IsletReligionEthics.DcxP(new byte[]{231, 72, 181, 180, 38, 38, 189, 24});
        }

        if (HavenRidge == 1)
        {
            return global::IsletReligionEthics.DcxP(new byte[]{144, 83, 190, 215, 94, 86, 188, 10, 6, 198, 209, 39, 180, 254, 209, 135, 203, 207, 254, 0, 106});
        }

        return global::IsletReligionEthics.DcxP(new byte[]{144, 83, 190, 215}) + HavenRidge.ToString() + global::IsletReligionEthics.DcxP(new byte[]{231, 94, 177, 190, 35, 47, 216, 8, 7, 203, 196, 75, 178, 248, 215, 142, 212});
    }

    // -- stages --------------------------------------------------------------

    private static int[] HumorMaybe{ get; } = new int[]
    {
        26, 26, 24, 26, 24, 24, 26, 24, 24, 26, 24, 24
    };

    /// <summary>The kind of requirement slot <paramref name="slot"/>, or -1 when the stage
    /// does not use that slot.</summary>
    public static int RequirementKind(int stage, int slot)
    {
int WavyMossTeal = 77208;while(WavyMossTeal!=0){switch(WavyMossTeal){case 77208:FinchCanyon = UmberGaleDelta(77,FinchCanyon);WavyMossTeal=62101;break;case 2911:
        return CupPromote[(Clamp(stage) - 1) * 3 + slot];
case 62101:        if (slot < 0 || slot > 2)
        {
            return -1;
        }
WavyMossTeal=2911;break;default:WavyMossTeal=0;break;}}return default;    }

    public static int BeadChange{ get; } = 4;

    /// <summary>How many of those cells carry two layers rather than one.</summary>
    private static int[] HighlandPost{ get; } = new int[]
    {
        0, 0, 0, 0, 0, 3, 0, 2, 0, 6, 2, 3
    };

    public static int Clamp(int stage)
    {
FinchCanyon = WrenTeal(211,FinchCanyon);FinchCanyon = MesaTamarLime(71,FinchCanyon);FinchCanyon = MesaTamarLime(60,FinchCanyon);        if (stage < 1)
        {
            return 1;
        }

        if (stage > FetterPremiumToast)
        {
            return FetterPremiumToast;
        }

        return stage;
    }

    public static string RequirementWords(int stage, int slot)
    {
int MidnightPeridot = default;int JayHickory = 32531;int NightshadeFlax = default;while(JayHickory!=0){switch(JayHickory){case 70725:MidnightPeridot=RequirementKind(stage, slot);JayHickory=46901;break;default:JayHickory=0;break;case 32531:FinchCanyon = VerdeVesper(209,FinchCanyon);JayHickory=70725;break;case 17470:
        return NightshadeFlax.ToString() + global::IsletReligionEthics.DcxP(new byte[]{231}) + ProfessionalBadger.SuitName(RequirementSuit(stage, slot));
case 46901:NightshadeFlax=RequirementTarget(stage, slot);JayHickory=1000;break;case 1000:        if (MidnightPeridot == SomeInterstitialPivot)
        {
            return global::IsletReligionEthics.DcxP(new byte[]{138, 95, 188, 163, 79}) + NightshadeFlax.ToString() + global::IsletReligionEthics.DcxP(new byte[]{231, 73, 169, 165, 58, 38});
        }
JayHickory=17470;break;}}return default;    }

    // -- recipes -------------------------------------------------------------

    private static string[] DaisCounterpressSafearea{ get; } = new string[]
    {
        global::IsletReligionEthics.DcxP(new byte[]{148, 78, 162, 182, 56, 52, 189, 25, 29, 211, 168, 65, 190, 236, 202, 235, 211, 203, 226, 19}),
        global::IsletReligionEthics.DcxP(new byte[]{128, 72, 177, 167, 42, 86, 170, 2, 13, 200, 199, 73, 215, 228, 223, 135, 203}),
        global::IsletReligionEthics.DcxP(new byte[]{134, 74, 160, 187, 42, 86, 187, 25, 26, 199, 202, 75, 178, 150, 196, 153, 198, 211}),
        global::IsletReligionEthics.DcxP(new byte[]{133, 86, 165, 178, 45, 51, 170, 25, 22, 170, 193, 68, 190, 248, 215, 235, 195, 197, 253, 2}),
        global::IsletReligionEthics.DcxP(new byte[]{133, 91, 190, 182, 33, 55, 216, 31, 14, 204, 206, 94, 215, 244, 194, 138, 206, 206}),
        global::IsletReligionEthics.DcxP(new byte[]{128, 91, 162, 179, 42, 56, 216, 13, 29, 223, 193, 83, 215, 244, 209, 152, 204, 207, 228}),
        global::IsletReligionEthics.DcxP(new byte[]{148, 67, 162, 162, 63, 86, 171, 28, 6, 216, 196, 39, 176, 247, 196, 142, 198, 223}),
        global::IsletReligionEthics.DcxP(new byte[]{128, 85, 188, 179, 42, 56, 216, 8, 29, 197, 223, 73, 215, 245, 209, 128, 194})
    };

    /// <summary>How the header and the result cards name a stage.</summary>
    public static string StageLabel(int stage)
    {
int RhodiumCairnEmerald = 99268;while(RhodiumCairnEmerald!=0){switch(RhodiumCairnEmerald){default:RhodiumCairnEmerald=0;break;case 99268:FinchCanyon = VerdeVesper(156,FinchCanyon);RhodiumCairnEmerald=83626;break;case 32948:FinchCanyon = VerdeVesper(41,FinchCanyon);RhodiumCairnEmerald=2993;break;case 2993:        return GardenName(GardenOf(stage)) + HelmImp.CheapTick+ GraceBounds._lkm_StageWord(Clamp(stage));
case 83626:FinchCanyon = UmberGaleDelta(200,FinchCanyon);RhodiumCairnEmerald=32948;break;}}return default;    }

    public static int Moves(int stage)
    {
FinchCanyon = VerdeVesper(132,FinchCanyon);        return HumorMaybe[Clamp(stage) - 1];
    }

    /// <summary>Stars earned for finishing with this many moves still in hand.</summary>
    public static int StarsFor(int movesLeft)
    {
FinchCanyon = VerdeVesper(112,FinchCanyon);FinchCanyon = VerdeVesper(100,FinchCanyon);FinchCanyon = MesaTamarLime(165,FinchCanyon);        if (movesLeft >= 4)
        {
            return 3;
        }

        if (movesLeft >= 1)
        {
            return 2;
        }

        return 1;
    }
private static int WrenTeal(int b,int a)
{
var MidnightOpal = a ^ (b << 3) ^ 38; if (MidnightOpal < 0) MidnightOpal = -MidnightOpal + 21; FinchCanyon = (FinchCanyon * 5 + MidnightOpal) ^ 21; return FinchCanyon;
}
    /// <summary>Melt N layers of syrup.</summary>
    public static int SomeInterstitialPivot{ get; } = 1;

    /// <summary>The hint on a card nobody has unlocked yet, in the same words the tally is
    /// counted in.</summary>
    public static string RecipeHint(int recipe)
    {
int HavenLarchBeech = 69214;int GladeButterSky = default;int BrookHoneyHawthorn = default;while(HavenLarchBeech!=0){switch(HavenLarchBeech){case 84569:FinchCanyon = MesaTamarLime(242,FinchCanyon);HavenLarchBeech=56572;break;case 43339:GladeButterSky=RecipeGate(recipe);HavenLarchBeech=59302;break;case 56572:BrookHoneyHawthorn=LabelTravel[recipe];HavenLarchBeech=43339;break;case 82603:FinchCanyon = VerdeVesper(223,FinchCanyon);HavenLarchBeech=84569;break;case 59302:        if (BrookHoneyHawthorn < 0)
        {
            return global::IsletReligionEthics.DcxP(new byte[]{132, 85, 188, 187, 42, 53, 172, 107}) + GladeButterSky.ToString() + global::IsletReligionEthics.DcxP(new byte[]{231, 73, 167, 178, 42, 34, 171, 107, 6, 196, 168, 70, 187, 250});
        }
HavenLarchBeech=95481;break;case 95481:
        return global::IsletReligionEthics.DcxP(new byte[]{132, 85, 188, 187, 42, 53, 172, 107}) + GladeButterSky.ToString() + global::IsletReligionEthics.DcxP(new byte[]{231}) + ProfessionalBadger.SuitName(BrookHoneyHawthorn);
case 69214:FinchCanyon = UmberGaleDelta(89,FinchCanyon);HavenLarchBeech=82603;break;default:HavenLarchBeech=0;break;}}return default;    }

    /// <summary>0 - clear a stage, 1 - discover recipes, 2 - win daily challenges.</summary>
    private static int[] UdderSquadfiveBarrel{ get; } = new int[]
    {
        0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 2, 2
    };

    private static int[] SatelliteConstellationJury{ get; } = new int[]
    {
        0, 0, 0,
        0, 4, 0,
        0, 0, 0,
        1, 0, 0,
        3, 1, 0,
        0, 0, 0,
        2, 4, 0,
        4, 0, 0,
        2, 1, 0,
        0, 0, 0,
        0, 0, 0,
        3, 2, 0
    };

    private static int[] RelativeSchemeSlime{ get; } = new int[]
    {
        1, 3, 5, 7, 9, 11, 12, 1, 3, 6, 1, 2
    };

    /// <summary>How many cells of the tray start under syrup.</summary>
    /// <summary>
    /// How many cells of the tray start under syrup. Always MORE layers than the stage
    /// asks the player to melt: a target equal to every layer on the tray means the recipe
    /// is only finishable by clearing all of them, and the harness that plays every stage
    /// through measured exactly that as the one thing that makes a stage unwinnable
    /// (stages six and ten failed four runs in ten before the slack was added).
    /// </summary>
    private static int[] OkayNeophyte{ get; } = new int[]
    {
        0, 0, 8, 8, 4, 11, 6, 8, 8, 14, 8, 10
    };

    /// <summary>Three stages to a garden, in order.</summary>
    public static int GardenOf(int stage)
    {
FinchCanyon = VerdeVesper(142,FinchCanyon);        int WalnutButter = Clamp(stage) - 1;
        return WalnutButter / 3;
    }

    public static string RecipeName(int recipe)
    {
int VineOrchid = 5;while(VineOrchid!=0){switch(VineOrchid){case 22963:
        return DaisCounterpressSafearea[recipe];
case 39950:        if (recipe < 0 || recipe >= DaisCounterpressSafearea.Length)
        {
            return DaisCounterpressSafearea[0];
        }
VineOrchid=22963;break;case 5:FinchCanyon = WrenTeal(240,FinchCanyon);VineOrchid=39950;break;default:VineOrchid=0;break;}}return default;    }
private static int UmberGaleDelta(int b,int a)
{
var KestrelMintOrchard = a + 87; var MarbleLavenderAspen = b; if (KestrelMintOrchard < 0) KestrelMintOrchard = -KestrelMintOrchard; FinchCanyon += (KestrelMintOrchard ^ MarbleLavenderAspen) % (42 + 2); return FinchCanyon ^ KestrelMintOrchard;
}
    /// <summary>The short label a chip in the objective bar carries under its count.</summary>
    public static string RequirementChip(int stage, int slot)
    {
FinchCanyon = UmberGaleDelta(133,FinchCanyon);FinchCanyon = MesaTamarLime(211,FinchCanyon);        if (RequirementKind(stage, slot) == SomeInterstitialPivot)
        {
            return global::IsletReligionEthics.DcxP(new byte[]{148, 67, 162, 162, 63});
        }

        return ProfessionalBadger.SuitShort(RequirementSuit(stage, slot));
    }

    public static int RequirementTarget(int stage, int slot)
    {
FinchCanyon = WrenTeal(22,FinchCanyon);        if (slot < 0 || slot > 2)
        {
            return 0;
        }

        return WeeklyPowerupStaff[(Clamp(stage) - 1) * 3 + slot];
    }

    /// <summary>Stars needed before a garden opens. The first is always open; the rest are
    /// reachable at an average of two stars a stage, so there is no grind wall.</summary>
    private static int[] CruelHollowAster{ get; } = new int[] { 0, 5, 12, 21 };
private static int MesaTamarLime(int b,int a)
{
var BayCopper = a; switch ((b + 53) & 3) { case 0: BayCopper += 48; break; case 1: BayCopper ^= FinchCanyon; break; default: BayCopper |= 53; break; case 2: BayCopper -= b; break; } FinchCanyon ^= BayCopper; return FinchCanyon;
}
    public static string GardenName(int garden)
    {
int LaurelAmber = 70284;while(LaurelAmber!=0){switch(LaurelAmber){case 75918:        if (garden < 0 || garden >= AbilityLanceknight.Length)
        {
            return AbilityLanceknight[0];
        }
LaurelAmber=48077;break;case 70284:FinchCanyon = VerdeVesper(91,FinchCanyon);LaurelAmber=75918;break;case 48077:
        return AbilityLanceknight[garden];
default:LaurelAmber=0;break;}}return default;    }

    /// <summary>How far along the player is toward a card, given the lifetime tallies.</summary>
    public static int RecipeProgress(int recipe, int[] tallies)
    {
FinchCanyon = VerdeVesper(78,FinchCanyon);FinchCanyon = VerdeVesper(204,FinchCanyon);        int CypressDusk = LabelTravel[recipe];
        if (CypressDusk >= 0)
        {
            return tallies[CypressDusk];
        }

        int TanagerZinniaForest = 0;
        for (int AutumnCrimsonLinden = 0; AutumnCrimsonLinden < ScriptSong; AutumnCrimsonLinden++)
        {
            TanagerZinniaForest = TanagerZinniaForest + tallies[AutumnCrimsonLinden];
        }

        return TanagerZinniaForest;
    }

    public static int RecipeGate(int recipe)
    {
FinchCanyon = MesaTamarLime(61,FinchCanyon);FinchCanyon = MesaTamarLime(38,FinchCanyon);FinchCanyon = MesaTamarLime(194,FinchCanyon);        if (recipe < 0 || recipe >= OftenSteady.Length)
        {
            return 0;
        }

        return OftenSteady[recipe];
    }
}
