using TMPro;
using UnityEngine;

/// <summary>
/// Every drawn asset of the game, held by serialized reference on the always-active app
/// root. Unity stores an asset reference as a GUID, so these bindings survive every renaming
/// pass - which is exactly why nothing in this project looks an image up by name or by path.
///
/// The ONLY serialized references here are ASSETS. A reference to another MonoBehaviour would
/// be stored as a scene fileID, and a pass that reshapes that class can orphan the binding so
/// the field silently resolves to null; every script that needs another script reaches it
/// through its Instance instead.
///
/// The art budget is the fixed drawing contract and nothing else exists: three backdrops, one
/// abstract mark, two navigation glyphs, five painted subjects and two drawn key faces. Every
/// plate, rim, channel, chevron, pip, gauge and ring on this prairie is cut from the ENGINE
/// nine-slice instead - the one surface that takes this palette cleanly and the one that can
/// never go missing.
/// </summary>
public sealed class BfdArt : MonoBehaviour
{
    [SerializeField] private Sprite _bgSplash;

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

    public static BfdArt Instance { get; private set; }

    /// <summary>The prairie mark: three nested drops stepping down inside an open horn. It
    /// carries no letters, here or anywhere - the name of this app exists only in the
    /// project settings.</summary>
    public Sprite Logo { get { return this._logo; } }

    /// <summary>A homestead seen head on. Symmetric, so it is never mirrored.</summary>
    public Sprite IconHome { get { return this._iconHome; } }

    /// <summary>Two timber bars forming a pause mark. Symmetric, never mirrored.</summary>
    public Sprite IconPause { get { return this._iconPause; } }

    /// <summary>The bison. Drawn side on FACING RIGHT, so a group walking to a basin on its
    /// left is the one thing in this project that is ever mirrored, and it is mirrored on
    /// purpose rather than by accident.</summary>
    public Sprite Bison { get { return this._sprite1; } }

    /// <summary>An empty clay basin, seen from a high three-quarter angle. Symmetric.</summary>
    public Sprite Basin { get { return this._sprite2; } }

    /// <summary>A timber sluice gate, closed. Symmetric, never mirrored.</summary>
    public Sprite Gate { get { return this._sprite3; } }

    /// <summary>The green reserve: reeds, standing water and a stone cairn. Symmetric.</summary>
    public Sprite Reserve { get { return this._sprite4; } }

    /// <summary>One unit of the barrel, drawn as a single drop. Symmetric.</summary>
    public Sprite Drop { get { return this._sprite5; } }

    /// <summary>The drawn rectangular key face. Keys draw it through its own nine-slice
    /// border so a painted rim keeps its size at any width.</summary>
    public Sprite KeyFace { get { return this._keyRect; } }

    /// <summary>The drawn round key face, worn by the two header pills of the map.</summary>
    public Sprite RoundFace { get { return this._keyRound; } }

    /// <summary>The engine nine-slice every plate, chip, channel and rim is cut from. A
    /// built-in sprite can never go missing, and its corner radius is a number rather than a
    /// drawing, which is what lets one kit carry the whole app.</summary>
    public Sprite Slice { get { return this._slice; } }

    public TMP_FontAsset Font { get { return this._font; } }

    /// <summary>The dawn prairie, behind the brand card.</summary>
    public Sprite BgSplash { get { return this.Backdrop(this._bgSplash, this._bgMain, this._bgGame); } }

    /// <summary>The prairie in full daylight, behind the menu and every sheet.</summary>
    public Sprite BgMain { get { return this.Backdrop(this._bgMain, this._bgGame, this._bgSplash); } }

    /// <summary>The surveyor's view of the dry soil, behind the map.</summary>
    public Sprite BgGame { get { return this.Backdrop(this._bgGame, this._bgMain, this._bgSplash); } }

    /// <summary>
    /// A picture is only worth stretching across a screen if it was really drawn as one.
    /// Only one backdrop is firmly on the fixed drawing contract, so another can come back
    /// from the spare-art stage a couple of hundred pixels wide; spread over 2400 units that
    /// is a blurry smear, and no gate catches it. Below the floor the picture is refused here
    /// and a real backdrop is used instead, so the worst case is the same prairie under three
    /// different washes rather than a broken screen.
    /// </summary>
    private Sprite Backdrop(Sprite wanted, Sprite first, Sprite second)
    {
        if (this.WideEnough(wanted))
        {
            return wanted;
        }

        if (this.WideEnough(first))
        {
            return first;
        }

        if (this.WideEnough(second))
        {
            return second;
        }

        return null;
    }

    private bool WideEnough(Sprite sprite)
    {
        if (sprite == null || sprite.texture == null)
        {
            return false;
        }

        return sprite.texture.width >= BfdConfig.BackdropFloorPx;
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
