using data;
using game;
using java.util;
using kairo.unity.surface;
using kairo.unity.ui;

namespace form;

public class SubForm : MyFormBase
{
	private string err_method;

	private int err_line;

	private UserData udat_;

	public const int TYPE_TALK = 0;

	public const int TYPE_DIALOG = 1;

	public const int TYPE_DIALOG_CHARA = 2;

	public const int TYPE_MAIN_MENU = 3;

	public const int TYPE_ADVENTURE_MENU = 4;

	public const int TYPE_DEVELOP_MENU = 5;

	public const int TYPE_SHOPPING_MENU = 6;

	public const int TYPE_ACTION_MENU = 7;

	public const int TYPE_SETTING_MENU = 8;

	public const int TYPE_INFO_MENU = 9;

	public const int TYPE_SYSTEM_MENU = 10;

	public const int TYPE_EVENT = 11;

	public const int TYPE_CONFIG = 12;

	public const int TYPE_MANUAL = 13;

	public const int TYPE_SAVE = 14;

	public const int TYPE_NEWS = 15;

	public const int TYPE_WAIT = 16;

	public const int TYPE_CLEARPOINT = 17;

	public const int TYPE_ENDING = 18;

	public const int TYPE_NO_MYMENU = 19;

	public const int TYPE_SAVE_MENU = 20;

	public const int TYPE_BUILD = 21;

	public const int TYPE_QUEST_SELECT = 22;

	public const int TYPE_QUEST_GATHER = 23;

	public const int TYPE_QUEST_GATHERANIME = 24;

	public const int TYPE_QUEST_GATHERLIST = 25;

	public const int TYPE_QUEST_GATHERLIST_SELECTING = 26;

	public const int TYPE_QUEST_GATHERLIST_ADD = 27;

	public const int TYPE_QUEST_START = 28;

	public const int TYPE_QUEST_INFO = 29;

	public const int TYPE_QUEST_FINISH = 30;

	public const int TYPE_QUEST_FINISH_MONSTER = 31;

	public const int TYPE_QUEST_FINISH_DUNGEON = 32;

	public const int TYPE_QUEST_CONTINUE = 33;

	public const int TYPE_INFO_TOWN = 34;

	public const int TYPE_INFO_MEMBERLIST = 35;

	public const int TYPE_INFO_INCOME = 36;

	public const int TYPE_INFO_ITEM = 37;

	public const int TYPE_INFO_EQUIP = 38;

	public const int TYPE_INFO_TENANT = 39;

	public const int TYPE_MEMBER_PRESENT = 40;

	public const int TYPE_DEVELMP_TOP = 41;

	public const int TYPE_DEVELMP_ITEMSELECT = 42;

	public const int TYPE_DEVELMP_RECIPESELECT = 43;

	public const int TYPE_DEVELMP_ANIME1 = 44;

	public const int TYPE_DEVELMP_OPEN_PARAM = 45;

	public const int TYPE_DEVELMP_GETRECIPE = 46;

	public const int TYPE_DEVELMP_CREATE = 47;

	public const int TYPE_AS_RANKUP_TOWN = 48;

	public const int TYPE_AS_RANKUP_TOWN_AUTO = 49;

	public const int TYPE_AS_RANKUP_TOWN_ANIME = 50;

	public const int TYPE_AS_EVENT_SELECT = 51;

	public const int TYPE_AS_EVENT_INFO = 52;

	public const int TYPE_AS_EVENT_ANIME = 53;

	public const int TYPE_AS_EVENT_AFTER = 54;

	public const int TYPE_CAMERAMOVE_MA = 55;

	public const int TYPE_CAMERAMOVE_MAA = 56;

	public const int TYPE_CAMERAMOVE_DUNGEON = 57;

	public const int TYPE_CAMERAMOVE_SELECTQUEST = 58;

	public const int TYPE_MANYAPPEAHUMAN = 59;

	public const int TYPE_CHARA_INFO = 60;

	public const int TYPE_CHARA_JOBCHANGE_LIST = 61;

	public const int TYPE_CHARA_JOBCHANGE_INFO = 62;

	public const int TYPE_CHARA_JOBCHANGE_ANIME = 63;

	public const int TYPE_CHARA_PRESENT_ITEMSELECT = 64;

	public const int TYPE_CHARA_PRESENT_ITEMSELECT_INFO = 65;

	public const int TYPE_CHARA_PRESENT_ANIME = 66;

	public const int TYPE_CHARA_PUTUP_BONUS = 67;

	public const int TYPE_CHARA_EQUIP_EFFECT = 68;

	public const int TYPE_CHARA_ITEM_EFFECT = 69;

	public const int TYPE_CHARA_LVMAX = 70;

	public const int TYPE_EQUIP_INFO = 71;

	public const int TYPE_EQUIP_INFO_FROM_TENANT = 72;

	public const int TYPE_EQUIP_INFO_FROM_PRESENT = 73;

	public const int TYPE_TENANT_INFO = 74;

	public const int TYPE_TENANT_ITEMSELECT = 75;

	public const int TYPE_TENANT_ANIME1 = 76;

	public const int TYPE_TENANT_ANIME2 = 77;

	public const int TYPE_TENANT_SERVICE = 78;

	public const int TYPE_TENANT_EQUIPLIST = 79;

	public const int TYPE_TENANT_RESIDENT_LIST = 80;

	public const int TYPE_TENANT_LVUP_ANIME = 81;

	public const int TYPE_TENANT_STREN_BONUS = 82;

	public const int TYPE_SHOPPING_TOP = 83;

	public const int TYPE_SHOPPING_ITEMSELECT = 84;

	public const int TYPE_SHOPPING_TENANT = 85;

	public const int TYPE_SHOPPING_ACT_AFTER = 86;

	public const int TYPE_MEDAL_LIST = 87;

	public const int TYPE_MEDAL_CELEMONY = 88;

	public const int TYPE_MONSTER_NEWAPPEAR = 89;

	public const int TYPE_MYHOME_TAX = 90;

	public const int TYPE_NEWGAME = 91;

	public const int TYPE_MONSTER_INFO = 92;

	public const int TYPE_GET_OBJ = 93;

	public const int TYPE_GET_OBJ_FROM_CHARA = 94;

	public const int TYPE_GET_OBJ_FROM_AWARD = 95;

	public const int TYPE_GET_MYHOME = 96;

	public const int TYPE_TP_LOCKOFF = 97;

	public const int TYPE_TAX_INCOME = 98;

	public const int TYPE_BOSS_APPEAR = 99;

	public const int TYPE_MANYMONSTER_APPEAR = 100;

	public int type_;

	private static readonly int[][] softLabels_;

	private const int MENU_BUILD = 0;

	private const int MENU_ADVENTURE = 1;

	private const int MENU_ACTION = 2;

	private const int MENU_DEVELOP = 3;

	private const int MENU_SHOPPING = 4;

	private const int MENU_INFO = 5;

	private const int MENU_SYSTEM = 6;

	private const int MENU_QUEST = 7;

	private const int MENU_QUEST_QUIT = 8;

	private const int MENU_PRESENT = 9;

	private const int MENU_RANKUP_TOWN = 10;

	private const int MENU_SHOP = 11;

	private const int MENU_ASEVENT = 12;

	private const int MENU_MAGICPOT = 13;

	private const int MENU_INFO_TOWN = 14;

	private const int MENU_INFO_MEMBERLIST = 15;

	private const int MENU_INFO_INCOME = 16;

	private const int MENU_INFO_ITEMLIST = 17;

	private const int MENU_INFO_EQUIPLIST = 18;

	private const int MENU_INFO_JOBLIST = 19;

	private const int MENU_SAVE = 20;

	private const int MENU_CONFIG = 21;

	private const int MENU_TUTORIAL = 22;

	private const int MENU_RANKING = 23;

	private const int MENU_EXIT = 24;

	private const int MENU_CONTINUE = 25;

	private const int MENU_NEWGAME = 26;

	private const int MENU_DELETE = 27;

	private const int MENU_TITLE = 28;

	private static readonly string[] MENU_STR;

	public const string BUTTONSTR_HAI_IIE = "はい\tいいえ";

	private int scrollValue_;

	public bool untilActiveHide_;

	public int select_;

	private int x_;

	private int y_;

	private int loopCounter_;

	public int frame_;

	public int frame2_;

	private string name_;

	private TextLayout textLay_;

	private int[][] menus_;

	private string[] selectButtons_;

	public int value1_;

	public int value2_;

	private string text_;

	public string[] textAry_;

	private int textIdx_;

	public int eventPage_;

	public int eventId_;

	private int pagesNum_;

	public int page_;

	public int page2_;

	public int humanCharaType_;

	public int humanCharaIndex_;

	private new SubForm dialog_;

	private SubForm dialog2_;

	private SubForm subForm_;

	public DelayEvent delayEvent_;

	private string talkArg_;

	private int nextIndex_;

	public Character2 chara_;

	public CharacterData charaData_;

	public Tenant tenant_;

	public TenantData tenantData_;

	public JobData jobData_;

	public QuestData questData_;

	public int getObjType_;

	public int getObjValue_;

	public int getObjValue2_;

	public int getObjFromDataId_;

	public int presentEva_;

	public string presentMsg_;

	public bool firstMedalList;

	public bool changeName;

	public const int CHARAINFO_CHASE_NG = 0;

	public const int CHARAINFO_CHASE_OK = 1;

	public int charaInfoChase;

	internal const int CONFIG_QUALITY = 0;

	internal const int CONFIG_SPEED = 1;

	internal const int CONFIG_BGM = 2;

	internal const int CONFIG_SE = 3;

	internal const int CONFIG_ORIENTATION = 4;

	internal static readonly string[] CONFIG_NAMES;

	internal static readonly string[][] CONFIG_VALUE_NAMES;

	internal static readonly int[] CONFIG_VALUES;

	internal static readonly bool[] CONFIG_VALUE_REVERSE;

	internal static readonly int[] CONFIG_VALUE_MAX;

	internal static readonly int CONFIG_EN_QUALITY;

	internal static readonly int CONFIG_EN_SPEED;

	internal static readonly int CONFIG_EN_BGM;

	internal static readonly int CONFIG_EN_SE;

	internal static readonly int CONFIG_EN_ORIENTATION;

	internal static readonly string[] CONFIG_EN_NAMES;

	internal static readonly string[][] CONFIG_EN_VALUE_NAMES;

	internal static readonly int[] CONFIG_EN_VALUES;

	internal static readonly bool[] CONFIG_EN_VALUE_REVERSE;

	internal static readonly int[] CONFIG_EN_VALUE_MAX;

	public const int EVENT_HAPPY = 0;

	public const int EVENT_UNHAPPY = 1;

	public const int EVENT_SPECIAL = 2;

	public const int EVENT_END = 3;

	private int[] eventIds_;

	private string[] eventTexts_;

	private int jingle_;

	private int[] EVENT_HAPPY_ANIME_OY;

	private int[] EVENT_SAD_ANIME_OY;

	private int saveState_;

	private const int NEWS_LINES = 6;

	public int dialogId_;

	public new int result_;

	public int arg1_;

	public int arg2_;

	public int wait_;

	private int inputFig_;

	public const int TALK_TYPE_SPCHARA = 0;

	public const int TALK_TYPE_CHARA = 1;

	public const int TALK_TYPE_MONSTER = 2;

	private static readonly int SC_MAINMENU_SELECT;

	private static readonly int SC_MAINMENU_NOTSELECT;

	private static readonly int SC_BUILD_TAB_SELECT;

	private static readonly int SC_BUILD_TAB_NOTSELECT;

	private static readonly int SC_BUILD_NAME;

	private static readonly int SC_BUILD_PRICE_BRACK;

	private static readonly int SC_BUILD_PRICE_RED;

	public static readonly int SC_WINDOW_TITLE;

	public static readonly int SC_WINDOW_TITLE2;

	public static readonly int SC_WINDOW_BLACK;

	public static readonly int SC_WINDOW_BTM_BLACK;

	public static readonly int SC_WINDOW_WHITE;

	public static readonly int SC_WINDOW_RED;

	public static readonly int SC_WINDOW_BLUE;

	public static readonly int SC_WINDOW_SELECT;

	public static readonly int SC_WINDOW_GRAY;

	public const int DEF_WSIZE_W1 = 220;

	public const int DEF_WSIZE_H1 = 168;

	public const int DEF_WSIZE_W2 = 110;

	public const int DEF_WSIZE_H2 = 80;

	public const int DEF_WSIZE_W3 = 228;

	public const int DEF_WSIZE_H3 = 181;

	public const int DEF_WSIZE_W4 = 220;

	public const int DEF_WSIZE_H4 = 175;

	public const int DEF_WSIZE_W5 = 170;

	public const int DEF_WSIZE_H5 = 125;

	public const int DEF_WSIZE_W6 = 228;

	public const int DEF_WSIZE_H6 = 176;

	public const int DEF_WSIZE_W7 = 220;

	public const int DEF_WSIZE_H7 = 186;

	public const int DEF_WSIZE_W8 = 220;

	public const int DEF_WSIZE_H8 = 128;

	public const int DEF_WSIZE_W9 = 220;

	public const int DEF_WSIZE_H9 = 135;

	public static readonly string[] TROPHY_NAME;

	public Vector[] buildList_;

	private const int BCATEGORY_END = 3;

	public Vector ary1;

	public Vector ary2;

	public Vector[] arys;

	public Quest quest_;

	public Tenant dungeon_;

	public ItemData itemData_;

	public WeaponData weaponData_;

	public ArmourData armourData_;

	public AccessoryData accessoryData_;

	public AsEventData asEventData_;

	public MagicPotRecipe magicPotRecipe_;

	public MonsterData monsterData_;

	public int twoFaceChara1_;

	public int twoFaceChara2_;

	public int questCommentIndex_;

	public static string ticketPriceMessage;

	public const string HISHOKO_NAME = "町村まち子";

	public const string PUMPKIN_NAME = "ﾊﾟﾝﾌﾟｷﾝ商会";

	public const string AWARD_NAME = "街協会の大臣";

	public static int FADE_TIME_V;

	public const int ITEMGETTYPE_MONEY = 0;

	public const int ITEMGETTYPE_TOWNPOINT = 1;

	public const int ITEMGETTYPE_CHARA = 2;

	public const int ITEMGETTYPE_TENANT = 3;

	public const int ITEMGETTYPE_JOB = 4;

	public const int ITEMGETTYPE_WEAPON = 5;

	public const int ITEMGETTYPE_ARMOUR = 6;

	public const int ITEMGETTYPE_ACCESSORY = 7;

	public const int ITEMGETTYPE_ITEM = 8;

	public const int ITEMGETTYPE_TENANTMOVE = 9;

	public const int ITEMGETTYPE_MEDAL = 10;

	public const int ITEMGETTYPE_ASEVENT = 11;

	public const int ITEMGETTYPE_MAX = 12;

	public static readonly string[] ITEMGETTYPE_NAME;

	public static readonly int[] ITEMGETTYPE_VALUE;

	public const int DUNGEONGATHER_ANIME_TIME_MIN = 100;

	public const int DUNGEONGATHER_ANIME_TIME_MAX = 200;

	public static readonly int[] DUNGEONGATHER_ANIME;

	public static int DUNGEONGATHER_ANIME_TIME;

	public static int DUNGEONGATHER_ANIME_END;

	public static int dungen_nameCnt;

	public static int dungen_listCnt;

	public const int DUNGEON_NAMETIME = 10;

	public const int EVENTMSG_ANIME_TIME = 40;

	public static readonly int[] DEVELWEAPON_ANIME_TIME1;

	public static readonly int[] DEVELWEAPON_ANIME_TIME2_ONE;

	public static readonly int[] MC_ANIME_TIME;

	public static readonly int[] MC_ANIME_TIME3;

	public static readonly int[] TENANTITEM_ANIME_TIME1;

	public static readonly int[] TENANTITEM_ANIME_TIME2;

	public static readonly int[] TENANTLVUP_ANIME_TIME1;

	public static readonly int[] TENANTLVUP_ANIME_TIME2;

	public static readonly int[] MANYHUMAN_ANIME;

	public static readonly int[] ADVERTISE_ANIME;

	public static readonly int[] PRESENT_ANIME_P1;

	public static readonly int[] PRESENT_ANIME;

	public static readonly int[] JOBCHANGE_ANIME_P1;

	public static readonly int[] JOBCHANGE_ANIME;

	public static readonly int[] RANKUP_ANIME;

	public static readonly int[] CHARAPUTUP_ANIME_TIME;

	public static readonly int[] CHARAITEM_ANIME_TIME;

	public static readonly int[] CHARAPUTUP_ANIME_TIME_OPEN;

	public static readonly int[] ASEVENT_ANIME_TIME;

	public static readonly int[] MPOT_ANIME_TIME1;

	public static readonly int[] GETMYHOME_ANIME1;

	public static readonly int[] GETMYHOME_ANIME2;

	public static readonly int[] TOWNRANKUP_ANIME;

	public static readonly int[] TOWNRANKUP_ANIME3;

	public static readonly int[][] TOWNRANKUP_ANIME_ALL;

	public static readonly int[] TOWNRANKUP_CARRYTIME;

	public static readonly int[] TOWNRANKUP_CARRYPY;

	public const int TRCX = 137;

	public const int TRCY = 130;

	public const int TRW = 14;

	public const int TRH1 = 13;

	public const int TRH2 = 5;

	public const int TR_DIS = 150;

	public static readonly int[] TROLDER;

	public static readonly int[][] TOWNRANKUP_POS;

	public static readonly int[] QUESTSTART_AID;

	public static readonly int[] QUESTSTART_ANIME_TIME;

	public static readonly int[] QUESTCONTINUE_ANIME_TIME;

	private static readonly string[] INFOTOWN_STR_FRONT;

	private static readonly string[] INFOTOWN_STR_BACK;

	public const int ADD_LIST_W = 40;

	public const int ADD_TSIZE = 30;

	public static readonly int[][] DLGSEL_TRECT;

	public int udArrowCnt;

	public const int UPARROW_ADDH = -10;

	public long touchInvalidTime_;

	public static int talkFormSpeed;

	public bool isPopFlag_;

	private static int MAINMENUBAR_ADD;

	private static int[][] WIDTH_DATA;

	private static int[] WIDTH;

	public const int C_WAIT = 15;

	public const int CLEARPOINT_MODE_INIT = 0;

	public const int CLEARPOINT_MODE_NAME = 1;

	public const int CLEARPOINT_MODE_CPOINT = 2;

	public const int CLEARPOINT_MODE_SCORE = 3;

	public const int CLEARPOINT_MODE_HIGHSCORE = 4;

	public const int CLEARPOINT_MODE_NEXT = 5;

	public const int CLEARPOINT_MODE_RESULT = 6;

	public const int CLEARPOINT_MODE_END = 7;

	public int clearPoint_mode;

	public int clearPoint_cnt;

	public int clearPoint_index;

	public static readonly int[] CLEARPOINT_ANIMETIME;

	public long clearPoint_score;

	public long clearPoint_highScore;

	private const int SPCHARA_HISHO = 0;

	private const int SPCHARA_PRESIDENT = 1;

	private const int SPCHARA_PUMPKIN = 2;

	private static readonly int[] SPCHARA_SEB;

	private static readonly int[] SPCHARA_IMG;

	public const int ICON_ITEM = 0;

	public const int ICON_ITEM_BACK = 1;

	public const int ICON_WEAPON = 2;

	public const int ICON_ARMOUR = 3;

	public const int ICON_ACCESSORY = 4;

	public const int ICON_BACK = 5;

	public const int ICON_MEDAL = 6;

	public const int ICON_BASEPARAM = 7;

	public const int ICON_EQUIPPARAM = 8;

	public const int ICON_TENANTINFO = 9;

	public const int ICON_WEAPON16 = 10;

	public const int ICON_ARMOUR16 = 11;

	public const int ICON_ACCESSORY16 = 12;

	public const int ICON_ASEVENT = 13;

	public const int ICON_MAGICPOT = 14;

	public const int ICON_ASEVENT16 = 15;

	public const int ICON_QUEST = 16;

	public const int SPCHARA_ID_HISHO = 0;

	public const int SPCHARA_ID_HISHO2 = 1;

	public const int SPCHARA_ID_PRESIDENT = 2;

	public const int SPCHARA_ID_PUMPKIN = 3;

	public const int SPCHARA_ID_AWARD = 4;

	public const int SPCHARA_ID_MINI_HISHO = 5;

	public const int SPCHARA_ID_MINI_PRESIDENT = 6;

	public const int SPCHARA_SEB_TATI = 0;

	public const int SPCHARA_SEB_GLAD = 1;

	public const int SPCHARA_SEB_SAD = 2;

	public const int SPCHARA_SEB_PASS = 3;

	public const int SPCHARA_SEB_LEFTMOVE = 4;

	public static string shopMode_helpMsg;

	public static int shopMode_helpMsgCnt;

	public static int shopMode_helpMsgMoney;

	public static readonly string[] SHOPMODE_HELPMSGS;

	public const string TBMODE_HELPMSG_WELCOME = "いらっしゃいませ";

	public const string TBMODE_HELPMSG_ALLWAYS = "まいどあり!";

	private static int fontSize;

	public override string ToString()
	{
		return null;
	}

	public SubForm()
		: base(0)
	{
	}

	public SubForm(int type)
		: base(0)
	{
	}

	public SubForm(int type, int value1)
		: base(0)
	{
	}

	public SubForm(int type, int x, int y)
		: base(0)
	{
	}

	public void InitDialog(string text, string buttons)
	{
	}

	public static SubForm MakeDialog(string text, string buttons)
	{
		return null;
	}

	public static SubForm MakeDialog(string text)
	{
		return null;
	}

	public static SubForm MakeDialog(string text, string buttons, int defaultSelect)
	{
		return null;
	}

	public static SubForm MakeNoMymenu(string text)
	{
		return null;
	}

	public static SubForm MakeWait(int wait)
	{
		return null;
	}

	public static SubForm MakeTalkForm(int msgId, string arg)
	{
		return null;
	}

	public static SubForm MakeTalkForm(int msgId, string arg, int change_charaType, int change_charaIndex)
	{
		return null;
	}

	public static SubForm MakeTalkForm(int characterIndex, string text, string arg)
	{
		return null;
	}

	public static SubForm MakeEvent(string var_event, string arg)
	{
		return null;
	}

	public static SubForm MakeNews(int id, string arg)
	{
		return null;
	}

	public override bool Init()
	{
		return false;
	}

	public bool Init2()
	{
		return false;
	}

	public override void Draw(Graphics g)
	{
	}

	private void _draw(Graphics g)
	{
	}

	private void _draw1_1(Graphics g)
	{
	}

	private void _draw1_2(Graphics g)
	{
	}

	private void _draw1_3(Graphics g)
	{
	}

	private void _draw2(Graphics g)
	{
	}

	private void _draw2_1(Graphics g)
	{
	}

	private void _draw2_2(Graphics g)
	{
	}

	private void _draw2_3(Graphics g)
	{
	}

	private void _draw2_4(Graphics g)
	{
	}

	public override bool Finish()
	{
		return false;
	}

	public override bool Resume()
	{
		return false;
	}

	public override bool Update()
	{
		return false;
	}

	public bool Update2()
	{
		return false;
	}

	private void AddMenu(int menuId, int state)
	{
	}

	private void DrawMenu2(Graphics g, int type)
	{
	}

	private int[] FrameMenu()
	{
		return null;
	}

	private int[] FrameMenu(int backResult)
	{
		return null;
	}

	public void DrawInputValue(Graphics g, int right, int top, int value, bool inputMode, bool active, int color, int fig)
	{
	}

	public bool IsMenu()
	{
		return false;
	}

	public bool IsMenuWatchDisp()
	{
		return false;
	}

	public bool IsDrawWindow()
	{
		return false;
	}

	public new static int GetBoxHeaderY(int boxTop)
	{
		return 0;
	}

	public new static int GetBoxFooterY(int boxBottom)
	{
		return 0;
	}

	public void DrawCommand(Graphics g, string str, int x, int y, bool active, bool cursor)
	{
	}

	public void DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, bool cursor)
	{
	}

	public void DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor)
	{
	}

	public static void Draw_upParam(Graphics g, int seb, int dx, int dy, int cnt)
	{
	}

	public static void Draw_upParam(Graphics g, int seb, int dx, int dy, int cnt, int anchor)
	{
	}

	public static void Draw_multiParam(Graphics g, int seb, int dx, int dy, int cnt)
	{
	}

	public static void Draw_multiParam(Graphics g, int seb, int dx, int dy, int cnt, int anchor)
	{
	}

	public static void Draw_up(Graphics g, int dx, int dy, int cnt, int padding)
	{
	}

	public void SetTicketWindowBtmMsg(string msg)
	{
	}

	public override bool CheckMainWindow()
	{
		return false;
	}

	public void Update_clearPoint()
	{
	}

	public void Draw_clearPoint(Graphics g)
	{
	}

	public static void Draw_btmMsg(Graphics g, string str, int dy)
	{
	}

	public static void Draw_btmMsg(Graphics g, string str, int dy, bool flgSelect, bool flgCursor, int widthMax = 200)
	{
	}

	public static void Draw_btmMsg(Graphics g, string str, int dx, int dy)
	{
	}

	public static void Draw_btmMsg(Graphics g, string str, int dx, int dy, bool flgSelect, bool flgCursor)
	{
	}

	public static void Draw_btmMsg_touch(Graphics g, string str, int dx, int dy, bool flgSelect, bool flgCursor, int touchSelectIndex, int clampW = -1)
	{
	}

	public static void Draw_btmMsg_touch(Graphics g, string str, int dx, int dy, bool flgSelect, bool flgCursor, int touchSelectIndex, TouchOption tp, int clampW = -1)
	{
	}

	public static void Draw_charaClip(Graphics g, int dx, int dy, int imgId, int direct)
	{
	}

	public static void Draw_charaClip(Graphics g, int dx, int dy, int imgId, int direct, int clipW, int clipH)
	{
	}

	public static void Draw_charaClip2(Graphics g, int dx, int dy, int imgId, int direct, int clipW, int clipH)
	{
	}

	public static void Draw_charaBackRect(Graphics g, int dx, int dy, int w, int h)
	{
	}

	public static void Draw_charaBackRect(Graphics g, int dx, int dy, int w, int h, int colorIn, int colorOut)
	{
	}

	public static void Draw_spCharaClip(Graphics g, int dx, int dy, int imgId, int direct)
	{
	}

	public static void Draw_spCharaClip(Graphics g, int dx, int dy, int imgId, int direct, int clipW, int clipH)
	{
	}

	public static void Draw_monster(Graphics g, int dx, int dy, int dataId, int direct)
	{
	}

	public void Draw_meter00(Graphics g, int dx, int dy, int value, int max)
	{
	}

	public void Draw_meter01(Graphics g, int dx, int dy, int value, int max)
	{
	}

	public void Draw_titleBarArrow(Graphics g, int windowW, int windowH)
	{
	}

	public static void Draw_icon(Graphics g, int dx, int dy, int iconMode, int iconIndex)
	{
	}

	public static void Draw_spChara(Graphics g, int dx, int dy, int spCharaId, int sp_seb, int direct, int cnt)
	{
	}

	public void Draw_btmCursor(Graphics g)
	{
	}

	public void Draw_btmCursor2(Graphics g)
	{
	}

	public void Draw_btmCursor(Graphics g, int dx, int dy)
	{
	}

	public void Draw_btmCursor(Graphics g, int f)
	{
	}

	public void Draw_btmCursor2(Graphics g, int f)
	{
	}

	public void Draw_btmCursor(Graphics g, int dx, int dy, int frame)
	{
	}

	public void SetPresentParam()
	{
	}

	public void UpdateQuestGatherList()
	{
	}

	public static void SetHelpMsg(string helpMsg, int price)
	{
	}

	public static void SetHelpMsgInit(int index)
	{
	}

	public static void UpdateHelpMsg(int index)
	{
	}

	public bool Update_asEventList()
	{
		return false;
	}

	public void Update_scrollValue(Vector ary1, int disp_max)
	{
	}

	public void UpdateSoftKeyBuildWIndow(int tenantDataId)
	{
	}

	private void DrawConfig_jp(Graphics g)
	{
	}

	private void DrawConfig_en(Graphics g)
	{
	}

	public static void SetFontSize(Graphics g, int size)
	{
	}

	public static void ResetFontSize(Graphics g)
	{
	}

	internal new static bool En()
	{
		return false;
	}

	public override int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}

	public static void Draw_dungeonInfo(Graphics g, Quest quest, int mode)
	{
	}

	public override bool ProcessBackKey()
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
