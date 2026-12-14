using System.Text;
using data;
using form;
using game;
using java.io;
using java.util;
using kairo.unity.form;
using kairo.unity.ui;
using kairo.unity.util;
using surface;

namespace main;

public class AppData
{
	public sealed class classString
	{
		public const int app_name = 2131034112;

		public const int ERROR_MESSAGE_LICENSING_CHECK = 2131034113;

		public const int ERROR_MESSAGE_LICENSING_ERROR00 = 2131034114;

		public const int ERROR_MESSAGE_LICENSING_ERROR01 = 2131034115;

		public const int ERROR_MESSAGE_LICENSING_ERROR02 = 2131034116;

		public const int ERROR_MESSAGE_LICENSING_ERROR03 = 2131034117;

		public const int ERROR_MESSAGE_LICENSING_ERROR04 = 2131034118;

		public const int ERROR_MESSAGE_LICENSING_ERROR05 = 2131034119;

		public const int ERROR_MESSAGE_LICENSING_ERROR = 2131034120;
	}

	private static AppData instance_;

	private static Canvas canvas_;

	private static UserData udat_;

	public const int APPLI_VERSION = 253;

	public static readonly int[] APPLI_VERSION_RESOURCE;

	public const int REGIST_WAIT = 1;

	public const int PID = 64;

	public static string CGI_COMMON_QUERY;

	public static string URL;

	public static string HOST;

	public static string URL_CGI;

	public static string URL_DAT;

	public static string SITE_URL;

	public static string VERSIONUP_URL;

	public const int CGI_REGIST = 0;

	public const int CGI_RANKING = 1;

	public const int CGI_REGIST_SCORE = 2;

	public const int CGI_GET_SCORE = 3;

	public static string[] CGI;

	public BootForm frmBoot_;

	public TitleForm frmTitle_;

	public GameForm frmGame_;

	public const int FORMID_BOOT = 0;

	public const int FORMID_TITLE = 1;

	public const int FORMID_SOCCER = 2;

	public const int FORMID_RANK = 3;

	public const int FORMID_SUB = 4;

	public const int FORMID_DEBUG = 5;

	public const int FORMID_TEST = 6;

	public const int FORMID_RACE = 7;

	public const int FORMID_PRINT = 8;

	public const int FORMID_GAME = 9;

	public const int RS_SYSTEM = 0;

	public const int RS_RESOURCE = 1;

	public const int RSSYS_SYSSAVE = 0;

	public const int RSSYS_SAVE1 = 1;

	public const int RSSYS_SAVE2 = 2;

	public const int RSSYS_AUTO1 = 3;

	public const int RSSYS_AUTO2 = 4;

	public const int RSRES_TEST = 0;

	public const int RSRES_COM = 1;

	public const int RSRES_MAPCHIP = 2;

	public const int RSRES_HUMAN = 3;

	public const int RSRES_MONSTER = 4;

	public const int RSRES_WEAPON = 5;

	public const int RSRES_EFFECT = 6;

	public const int RSRES_COM2 = 7;

	public const int RSRES_MAP = 8;

	public const int RSRES_EVENT = 9;

	public const int RSRES_XLS = 10;

	public const int RSRES_TITLE = 11;

	public const int RSRES_SOUND = 12;

	public const int RSRES_END = 13;

	public static string[] strDatFileName_;

	public static int[] dateFileHead_;

	public const int RSSYS_SIZE_SYSSAME = 8192;

	public const int RSSYS_SIZE_SAVE1 = 56320;

	public static readonly string[][] RSFILENAMESS;

	public const int RESHUMAN_IMG_PLAYER00 = 0;

	public const int RESHUMAN_IMG_PLAYER01 = 1;

	public const int RESHUMAN_SEB_WALK = 0;

	public const int RESHUMAN_SEB_SLASH = 4;

	public const int RESHUMAN_SEB_JAMPGLAD = 8;

	public const int RESHUMAN_SEB_DOWN = 12;

	public const int RESHUMAN_SEB_HAVEWALK = 16;

	public const int RESHUMAN_SEB_MAGIC = 20;

	public const int RESHUMAN_SEB_BUY = 24;

	public const int RESMONSTER_IMG_MONSTER_S_00 = 0;

	public const int RESMONSTER_IMG_MONSTER_M_00 = 30;

	public const int RESMONSTER_IMG_MONSTER_L_00 = 60;

	public const int RESMONSTER_SEB_WALK_S = 0;

	public const int RESMONSTER_SEB_WALK_M = 4;

	public const int RESMONSTER_SEB_WALK_L = 8;

	public const int RESCOM_IMG_ROAD4BLOCK00 = 0;

	public const int RESCOM_IMG_MAIN_PLAYERCURSOR01 = 1;

	public const int RESCOM_IMG_MAIN_PLAYERCURSOR02 = 2;

	public const int RESCOM_IMG_SHADOW00 = 3;

	public const int RESCOM_IMG_DOOR00 = 5;

	public const int RESCOM_IMG_TREASURE00 = 6;

	public const int RESCOM_IMG_FUKIDASHI_BACK = 7;

	public const int RESCOM_IMG_DUNGEON_BAR = 8;

	public const int RESCOM_IMG_TREASUREICON00 = 9;

	public const int RESCOM_IMG_WND_ICON = 10;

	public const int RESCOM_IMG_ICON_NICO00 = 11;

	public const int RESCOM_IMG_ICON_WEAPON00 = 12;

	public const int RESCOM_IMG_ICON_STAR00 = 13;

	public const int RESCOM_IMG_TENT00 = 14;

	public const int RESCOM_IMG_CURSOR_RECT00 = 15;

	public const int RESCOM_IMG_CURSOR_RECT01 = 16;

	public const int RESCOM_IMG_DESTRUCT = 17;

	public const int RESCOM_IMG_TOWNPOINTBAR = 18;

	public const int RESCOM_IMG_BAR_MIDDLEWINDOW = 19;

	public const int RESCOM_IMG_ICON_ARMOUR00 = 20;

	public const int RESCOM_IMG_ICON_ACCESSRY00 = 21;

	public const int RESCOM_IMG_EF_PINCH = 22;

	public const int RESCOM_IMG_EF_SLASHLOCUS = 23;

	public const int RESCOM_IMG_ICON_BACK00 = 24;

	public const int RESCOM_IMG_MENU = 25;

	public const int RESCOM_IMG_TOP_BAR = 26;

	public const int RESCOM_IMG_ARROW00 = 27;

	public const int RESCOM_IMG_WND_BACK = 28;

	public const int RESCOM_IMG_WND_BAR = 29;

	public const int RESCOM_IMG_ICON_RESULT00 = 31;

	public const int RESCOM_IMG_DEVELWEAPON00 = 32;

	public const int RESCOM_IMG_DEVELWEAPON01 = 33;

	public const int RESCOM_IMG_DEVELWEAPON02 = 34;

	public const int RESCOM_IMG_ICON_MEDAL00 = 35;

	public const int RESCOM_IMG_ICON_PARAM = 37;

	public const int RESCOM_IMG_WND_LV = 38;

	public const int RESCOM_IMG_MP_BACK = 39;

	public const int RESCOM_IMG_MP_CHARA = 40;

	public const int RESCOM_IMG_MP_POT = 41;

	public const int RESCOM_IMG_MP_BAR = 42;

	public const int RESCOM_IMG_MP_FIRE = 43;

	public const int RESCOM_IMG_MP_LADDER = 44;

	public const int RESCOM_IMG_MAGICBALL = 45;

	public const int RESCOM_IMG_BUILDANIME00 = 46;

	public const int RESCOM_IMG_BUILDANIME01 = 47;

	public const int RESCOM_IMG_BUILDANIME02 = 48;

	public const int RESCOM_IMG_EFF_TENANTUSE00 = 49;

	public const int RESCOM_IMG_WND_EXP = 50;

	public const int RESCOM_IMG_EF_PUTUP = 51;

	public const int RESCOM_IMG_CHARAEVENTMARK = 52;

	public const int RESCOM_IMG_TENANT_MYHOME00 = 53;

	public const int RESCOM_IMG_TENANT_MYHOME01 = 54;

	public const int RESCOM_IMG_FENCE01 = 64;

	public const int RESCOM_IMG_CURSOR_RECT02 = 65;

	public const int RESCOM_IMG_QUEST_MONSTERMARK = 66;

	public const int RESCOM_IMG_RESTBAR00 = 67;

	public const int RESCOM_IMG_EFF_OPEN00 = 68;

	public const int RESCOM_IMG_EFF_OPEN01 = 69;

	public const int RESCOM_IMG_FINGER_R = 70;

	public const int RESCOM_IMG_FINGER_D = 71;

	public const int RESCOM_IMG_ARROW01 = 72;

	public const int RESCOM_IMG_ARROW02 = 74;

	public const int RESCOM_IMG_RANK_GRADE = 75;

	public const int RESCOM_IMG_HISHO_TALK = 77;

	public const int RESCOM_IMG_BTMBAR = 78;

	public const int RESCOM_IMG_CURSOR = 80;

	public const int RESCOM_IMG_PRESENET00 = 82;

	public const int RESCOM_IMG_EF_HIT = 83;

	public const int RESCOM_IMG_MENURT00 = 84;

	public const int RESCOM_IMG_MENURT01 = 85;

	public const int RESCOM_IMG_MENURT02 = 86;

	public const int RESCOM_IMG_WND_EXPBAR = 87;

	public const int RESCOM_IMG_WND_ATO = 88;

	public const int RESCOM_IMG_EFF_CURTAINBACK = 89;

	public const int RESCOM_IMG_STAR = 90;

	public const int RESCOM_IMG_ICON_TENANTINFO = 91;

	public const int RESCOM_IMG_TENANT_BONUS = 92;

	public const int RESCOM_IMG_CHARA_MINI = 93;

	public const int RESCOM_IMG_MYHOMEBACK = 94;

	public const int RESCOM_IMG_ICON_SEASON = 95;

	public const int RESCOM_IMG_EF_LVUP = 96;

	public const int RESCOM_IMG_TREASURE01 = 97;

	public const int RESCOM_IMG_TENANT_RESIDENT = 98;

	public const int RESCOM_IMG_NUMBER01 = 100;

	public const int RESCOM_IMG_NUMBER02 = 101;

	public const int RESCOM_IMG_NUMBER03 = 102;

	public const int RESCOM_IMG_NUMBER05 = 103;

	public const int RESCOM_IMG_NUMBER06 = 104;

	public const int RESCOM_IMG_NUMBER08 = 105;

	public const int RESCOM_IMG_NUMBER09 = 106;

	public const int RESCOM_IMG_NUMBER10 = 107;

	public const int RESCOM_IMG_NUMBER11 = 108;

	public const int RESCOM_IMG_NUMBER12 = 109;

	public const int RESCOM_IMG_SMILE00 = 115;

	public const int RESCOM_IMG_FUKIDASHI_BACK01 = 116;

	public const int RESCOM_IMG_ASEVENTBACK = 117;

	public const int RESCOM_IMG_ICON_MAGICPOT = 118;

	public const int RESCOM_IMG_MOVETENANT = 119;

	public const int RESCOM_IMG_EFF_TUSE04 = 120;

	public const int RESCOM_IMG_WND_CONNER01 = 121;

	public const int RESCOM_IMG_BUILDANIME_CHARA = 122;

	public const int RESCOM_IMG_BTMBAR_POPULAR00 = 123;

	public const int RESCOM_IMG_BTMBAR_POPULAR01 = 124;

	public const int RESCOM2_IMG_WND_NEWSLOGO = 125;

	public const int RESCOM_IMG_CHARA_HISHOKO01 = 126;

	public const int RESCOM_IMG_DPBAR_BACK = 127;

	public const int RESCOM_IMG_ICON_OBJROOTS = 128;

	public const int RESCOM_IMG_WND_MAX = 129;

	public const int RESCOM_IMG_ICON_ASEVENT = 131;

	public const int RESCOM_IMG_RANKUP_STAR = 132;

	public const int RESCOM_IMG_RANKUP_FRAME = 133;

	public const int RESCOM_IMG_EFF_OPEN02 = 134;

	public const int RESCOM_IMG_ASEVENT_BACK = 135;

	public const int RESCOM_IMG_EFF_TENANTSTREN = 136;

	public const int RESCOM_IMG_EFF_DUNGEONSEARCH = 141;

	public const int RESCOM_IMG_CURSOR_NO = 142;

	public const int RESCOM_IMG_WNDPOINT = 143;

	public const int RESCOM_IMG_EFF_COIN = 144;

	public const int RESCOM_IMG_QUEST_MONSTERMARK01 = 145;

	public const int RESCOM_IMG_WND_NEW = 147;

	public const int RESCOM_IMG_WND_GET = 148;

	public const int RESCOM_IMG_EFF_EQUIPSTOCK = 150;

	public const int RESCOM_IMG_MENURT04 = 151;

	public const int RESCOM_IMG_ICON_QUEST = 152;

	public const int RESCOM_IMG_ARROW03 = 153;

	public const int RESCOM_IMG_CURSOR_RECT03 = 154;

	public const int RESCOM_IMG_ROAD4BLOCK01 = 155;

	public const int RESCOM_IMG_WND_MENUICON = 168;

	public const int RESCOM_IMG_CHARA_PRESIDENT = 171;

	public const int RESCOM_IMG_CHARA_HISHOKO = 172;

	public const int RESCOM_IMG_CHARA_PUMPKIN = 173;

	public const int RESCOM_IMG_CHARA_AWARD = 174;

	public const int RESCOM_IMG_CHARA_PRESIDENTCURRY = 175;

	public const int RESCOM_IMG_CHARA_AWARD01 = 176;

	public const int RESCOM_IMG_SAVELOAD = 177;

	public const int RESCOM_IMG_PPL = 178;

	public const int RESCOM_SEB_MENU = 0;

	public const int RESCOM_SEB_ARROW00 = 1;

	public const int RESCOM_SEB_ARROW01 = 2;

	public const int RESCOM_SEB_ARROW02 = 3;

	public const int RESCOM_SEB_WND_BACK = 4;

	public const int RESCOM_SEB_WND_BAR = 5;

	public const int RESCOM_SEB_WND_CONNER = 6;

	public const int RESCOM_SEB_WND_MENUICON = 7;

	public const int RESCOM_SEB_NUMBER01 = 8;

	public const int RESCOM_SEB_NUMBER02 = 9;

	public const int RESCOM_SEB_NUMBER03 = 10;

	public const int RESCOM_SEB_NUMBER04 = 11;

	public const int RESCOM_SEB_NUMBER05 = 12;

	public const int RESCOM_SEB_NUMBER06 = 13;

	public const int RESCOM_SEB_NUMBER07 = 14;

	public const int RESCOM_SEB_NUMBER08 = 15;

	public const int RESCOM_SEB_NUMBER09 = 16;

	public const int RESCOM_SEB_NUMBER10 = 17;

	public const int RESCOM_SEB_NUMBER11 = 18;

	public const int RESCOM_SEB_NUMBER12 = 19;

	public const int RESCOM_SEB_NUMBER13 = 20;

	public const int RESCOM_SEB_FINGER_R = 21;

	public const int RESCOM_SEB_FINGER_L = 22;

	public const int RESCOM_SEB_FINGER_D = 23;

	public const int RESCOM_SEB_ICON_SEASON = 24;

	public const int RESCOM_SEB_SHADOW00 = 25;

	public const int RESCOM_SEB_DOOR00 = 26;

	public const int RESCOM_SEB_TREASURE00 = 27;

	public const int RESCOM_SEB_FUKIDASHI_BACK = 28;

	public const int RESCOM_SEB_ICON_NICO00 = 29;

	public const int RESCOM_SEB_EF_LVUP = 30;

	public const int RESCOM_SEB_CHARA_HISHOKO = 31;

	public const int RESCOM_SEB_ICON_WEAPON00 = 32;

	public const int RESCOM_SEB_ICON_STAR00 = 33;

	public const int RESCOM_SEB_TENT00 = 34;

	public const int RESCOM_SEB_CURSOR_RECT00 = 35;

	public const int RESCOM_SEB_CURSOR_RECT01 = 36;

	public const int RESCOM_SEB_DESTRUCT = 37;

	public const int RESCOM_SEB_CHARA_PUMPKIN = 38;

	public const int RESCOM_SEB_EF_PINCH = 39;

	public const int RESCOM_SEB_EF_SLASHLOCUS00 = 40;

	public const int RESCOM_SEB_EF_SLASHLOCUS01 = 41;

	public const int RESCOM_SEB_EF_SLASHLOCUS02 = 42;

	public const int RESCOM_SEB_EF_SLASHLOCUS03 = 43;

	public const int RESCOM_SEB_ICON_RESULT00 = 44;

	public const int RESCOM_SEB_DEVELWEAPON01 = 45;

	public const int RESCOM_SEB_CHARA_PRESIDENT = 46;

	public const int RESCOM_SEB_MP_BACK = 46;

	public const int RESCOM_SEB_MP_CHARA = 47;

	public const int RESCOM_SEB_MP_POT = 48;

	public const int RESCOM_SEB_MP_BAR = 49;

	public const int RESCOM_SEB_MP_FIRE = 50;

	public const int RESCOM_SEB_MP_LADDER = 51;

	public const int RESCOM_SEB_MAGICBALL = 52;

	public const int RESCOM_SEB_BUILDANIME00 = 53;

	public const int RESCOM_SEB_BUILDANIME01 = 54;

	public const int RESCOM_SEB_BUILDANIME02 = 55;

	public const int RESCOM_SEB_TF_STAR00 = 56;

	public const int RESCOM_SEB_TF_PRICE00 = 57;

	public const int RESCOM_SEB_TF_QUALITY00 = 58;

	public const int RESCOM_SEB_TF_CHARM00 = 59;

	public const int RESCOM_SEB_WND_EXP = 60;

	public const int RESCOM_SEB_EF_PUTUP = 61;

	public const int RESCOM_SEB_CHARAEVENTMARK = 62;

	public const int RESCOM_SEB_FENCE010 = 63;

	public const int RESCOM_SEB_FENCE011 = 64;

	public const int RESCOM_SEB_FENCE012 = 65;

	public const int RESCOM_SEB_CURSOR_RECT02 = 66;

	public const int RESCOM_SEB_QUEST_MONSTERMARK = 67;

	public const int RESCOM_SEB_EFF_OPEN00 = 68;

	public const int RESCOM_SEB_EFF_TUSE00 = 69;

	public const int RESCOM_SEB_EFF_TUSE01 = 70;

	public const int RESCOM_SEB_EFF_TUSE02 = 71;

	public const int RESCOM_SEB_CHARA_AWARD = 72;

	public const int RESCOM_SEB_PRESENET00 = 73;

	public const int RESCOM_SEB_EF_HIT = 74;

	public const int RESCOM_SEB_MENURT00 = 75;

	public const int RESCOM_SEB_MENURT01 = 76;

	public const int RESCOM_SEB_EFF_CURTAINBACK = 77;

	public const int RESCOM_SEB_STAR = 78;

	public const int RESCOM_SEB_TENANT_BONUS = 79;

	public const int RESCOM_SEB_CHARA_MINI = 80;

	public const int RESCOM_SEB_TENANT_RESIDENT = 81;

	public const int RESCOM_SEB_TENANT_MYHOME00 = 82;

	public const int RESCOM_SEB_TENANT_MYHOME01 = 83;

	public const int RESCOM_SEB_SMILE00 = 84;

	public const int RESCOM_SEB_EFF_TUSE04 = 85;

	public const int RESCOM_SEB_BUILDANIME_CHARA = 86;

	public const int RESCOM_SEB_CHARA_HISHOKO01 = 87;

	public const int RESCOM_SEB_ICON_OBJROOTS = 88;

	public const int RESCOM_SEB_RANKUP_STAR = 89;

	public const int RESCOM_SEB_CHARA_PRESIDENTCURRY = 90;

	public const int RESCOM_SEB_EFF_OPEN02 = 91;

	public const int RESCOM_SEB_EFF_TENANTSTREN = 92;

	public const int RESCOM_SEB_EFF_DUNGEONSEARCH = 93;

	public const int RESCOM_SEB_EFF_COIN = 94;

	public const int RESCOM_SEB_CHARA_AWARD01 = 95;

	public const int RESCOM_SEB_FUKIDASHI = 96;

	public const int RESCOM_SEB_EFF_EQUIPSTOCK = 97;

	public const int RESCOM_SEB_ICON_PARAM00 = 98;

	public const int RESCOM_SEB_ARROW03 = 99;

	public const int RESCOM_SEB_CURSOR_RECT03 = 100;

	public const int RESCOM_SEB_BOUKEN2_ICON = 101;

	public const int RESCOM2_IMG_MPOT_EVENT = 0;

	public const int RESCOM2_IMG_MONSTER_MONEY = 1;

	public const int RESCOM2_IMG_ICON_SHOPTOP = 2;

	public const int RESCOM2_IMG_NOT_GOTHROUGH = 3;

	public const int RESCOM2_IMG_FRAME = 4;

	public const int RESCOM2_IMG_BUILDCATEGORYBACK = 10;

	public const int RESCOM2_SEB_MONSTER_MONEY = 0;

	public const int RESCOM2_SEB_ICON_SHOPTOP = 1;

	public const int RESCOM2_SEB_NOT_GOTHROUGH = 2;

	public const int RESCOM2_SEB_BUILDCATEGORYBACK = 3;

	public const int RESCOM2_SEB_FRAME = 4;

	public const int RESCOM2_SEB_TOUCH_SCR_BAR = 5;

	public const int RESCOM2_SEB_TOUCH_SCR_ARW = 6;

	public const int RESCOM2_SEB_TOUCH_ARROW = 7;

	public const int RESEVENT_IMG_NORMAL = 0;

	public const int RESEVENT_IMG_CHARAGLAD00 = 1;

	public const int RESEVENT_IMG_CHARAGLAD01 = 2;

	public const int RESEVENT_IMG_CHARAGLAD02 = 3;

	public const int RESEVENT_IMG_CHARASAD00 = 4;

	public const int RESEVENT_IMG_CHARASAD01 = 5;

	public const int RESEVENT_IMG_CHARASAD02 = 6;

	public const int RESEVENT_IMG_FIREWORK = 7;

	public const int RESEVENT_IMG_BACKMINI = 8;

	public const int RESEVENT_IMG_BACK_GLAD = 9;

	public const int RESEVENT_IMG_BACK_SAD = 10;

	public const int RESEVENT_IMG_MC_BACK = 11;

	public const int RESEVENT_IMG_MC_CHARA = 12;

	public const int RESEVENT_IMG_MC_BACK2 = 13;

	public const int RESEVENT_IMG_ITEMGET_BACK = 14;

	public const int RESEVENT_IMG_BACKMINI01 = 15;

	public const int RESEVENT_IMG_BACKMINI02 = 16;

	public const int RESEVENT_SEB_CHARAGLAD00 = 0;

	public const int RESEVENT_SEB_CHARAGLAD01 = 1;

	public const int RESEVENT_SEB_CHARAGLAD02 = 2;

	public const int RESEVENT_SEB_CHARASAD00 = 3;

	public const int RESEVENT_SEB_CHARASAD01 = 4;

	public const int RESEVENT_SEB_CHARASAD02 = 5;

	public const int RESEVENT_SEB_MC_CHARA = 6;

	public const int RESWEAPON_IMG_SWORD = 0;

	public const int RESWEAPON_IMG_CANE = 1;

	public const int RESWEAPON_IMG_BOW = 2;

	public const int RESWEAPON_IMG_SPEAR = 3;

	public const int RESWEAPON_SEB_SWORD = 0;

	public const int RESWEAPON_SEB_BOW = 4;

	public const int RESWEAPON_SEB_SPEAR = 8;

	public const int RESWEAPON_SEB_GREATSWORD = 12;

	public const int RESEFFECT_IMG_EFF00 = 0;

	public const int RESEFFECT_IMG_EFF01 = 1;

	public const int RESEFFECT_IMG_EFF02 = 2;

	public const int RESEFFECT_IMG_EFF03 = 3;

	public const int RESEFFECT_IMG_SATSMOKE00 = 4;

	public const int RESEFFECT_IMG_CHARGE = 5;

	public const int RESEFFECT_IMG_DROPITEM = 6;

	public const int RESEFFECT_IMG_SATSMOKE01 = 7;

	public const int RESEFFECT_IMG_SATSMOKE02 = 8;

	public const int RESEFFECT_IMG_SATSMOKE03 = 9;

	public const int RESEFFECT_IMG_AURA00 = 10;

	public const int RESEFFECT_IMG_MISS = 11;

	public const int RESEFFECT_IMG_CHARGE01 = 12;

	public const int RESEFFECT_IMG_CHARGEWIND = 13;

	public const int RESEFFECT_IMG_AURA10 = 14;

	public const int RESEFFECT_IMG_AURA11 = 15;

	public const int RESEFFECT_IMG_AURA12 = 16;

	public const int RESEFFECT_IMG_AURA13 = 17;

	public const int RESEFFECT_IMG_MA_FIRE00 = 20;

	public const int RESEFFECT_IMG_MA_ICE00 = 21;

	public const int RESEFFECT_IMG_MA_LIGHTINIG00 = 22;

	public const int RESEFFECT_SEB_EFF00 = 0;

	public const int RESEFFECT_SEB_EFF01 = 1;

	public const int RESEFFECT_SEB_EFF02 = 2;

	public const int RESEFFECT_SEB_EFF03 = 3;

	public const int RESEFFECT_SEB_SATSMOKE00 = 4;

	public const int RESEFFECT_SEB_CHARGE = 5;

	public const int RESEFFECT_SEB_DROPITEM = 6;

	public const int RESEFFECT_SEB_SATSMOKE01 = 7;

	public const int RESEFFECT_SEB_SATSMOKE02 = 8;

	public const int RESEFFECT_SEB_SATSMOKE03 = 9;

	public const int RESEFFECT_SEB_AURA00 = 10;

	public const int RESEFFECT_SEB_MISS = 11;

	public const int RESEFFECT_SEB_CHARGEWIND = 12;

	public const int RESEFFECT_SEB_AURA10 = 13;

	public const int RESEFFECT_SEB_AURA11 = 14;

	public const int RESEFFECT_SEB_AURA12 = 15;

	public const int RESEFFECT_SEB_AURA13 = 16;

	public const int RESEFFECT_SEB_MA_FIRE00 = 17;

	public const int RESEFFECT_SEB_MA_ICE00 = 18;

	public const int RESEFFECT_SEB_MA_LIGHTINIG00 = 19;

	public ResourceManager resCom_;

	public ResourceManager resCom2_;

	public ResourceManager resHuman_;

	public ResourceManager resMapChip_;

	public ResourceManager resEvent_;

	public ResourceManager resWeapon_;

	public ResourceManager resMonster_;

	public ResourceManager resEffect_;

	public ResourceManager resAmazonBnr_;

	public static readonly string[][] SOUND_FILENAME;

	public const int RESSOUND_SND_BGM_TITLE = 0;

	public const int RESSOUND_SND_BGM_MAIN1 = 1;

	public const int RESSOUND_SND_BGM_BATTLE = 2;

	public const int RESSOUND_SND_BGM_HAPPY = 3;

	public const int RESSOUND_SND_SE_YOROKOBI = 4;

	public const int RESSOUND_SND_SE_YOROKOBI_SHORT = 5;

	public const int RESSOUND_SND_SE_KANASHIMI = 6;

	public const int RESSOUND_SND_06DECIDE = 7;

	public const int RESSOUND_SND_SE_KIRAN1 = 8;

	public const int RESSOUND_SND_SE_MISS = 9;

	public const int RESSOUND_SND_SE_MAGICSTART = 10;

	public const int RESSOUND_SND_SE_BU = 11;

	public const int RESSOUND_SND_SE_B00 = 12;

	public const int RESSOUND_SND_SE_B01 = 13;

	public const int RESSOUND_SND_SE_B02 = 14;

	public const int RESSOUND_SND_SE_B03_SPEAR = 15;

	public const int RESSOUND_SND_SE_MA_HEAL00 = 16;

	public const int RESSOUND_SND_SE_MA_FIRE00 = 17;

	public const int RESSOUND_SND_SE_MA_ICE00 = 18;

	public const int RESSOUND_SND_SE_MA_LIGHTING00 = 19;

	public const int RESSOUND_SND_SE_LVUP = 20;

	public const int RESSOUND_SND_SE_07 = 21;

	public const int RESSOUND_SND_SE_08 = 22;

	public const int RESSOUND_SND_SE_04 = 23;

	public const int RESSOUND_SND_SE_05 = 24;

	public const int RESSOUND_SND_SE_KIRAN2 = 25;

	public static readonly int[] BGM;

	public static readonly int[] SE;

	public static readonly int[] SHOP_SE;

	public int shopSeIndex;

	public ResourceManager resSound_;

	public const int SOFT_NONE = 0;

	public const int SOFT_END = 1;

	public const int SOFT_MODORU = 2;

	public const int SOFT_SAVE = 3;

	public const int SOFT_MENU = 4;

	public const int SOFT_SITE = 5;

	public const int SOFT_CHANGE = 6;

	public const int SOFT_INFO = 7;

	public const int SOFT_SCOPE = 8;

	public const int SOFT_INVERSION = 9;

	public const int SOFT_DISCONTINUE = 10;

	public const int SOFT_JOBCHANGE = 11;

	public const int SOFT_START = 12;

	public const int SOFT_CANCEL = 13;

	public const int SOFT_PRODUCT = 14;

	public static readonly string[] softLabels_;

	public const int SYSSAVEP_END = 0;

	public static readonly Property[] defSysSaveP_;

	public const int SYSSAVEI_VER = 0;

	public const int SYSSAVEI_FLAG = 1;

	public const int SYSSAVEI_DLCNT = 2;

	public const int SYSSAVEI_BGM_LEVEL = 3;

	public const int SYSSAVEI_SE_LEVEL = 4;

	public const int SYSSAVEI_REGIST_WAIT = 5;

	public const int SYSSAVEI_SAVE1_DATE = 6;

	public const int SYSSAVEI_SAVE2_DATE = 7;

	public const int SYSSAVEI_CURRENT_SAVE = 8;

	public const int SYSSAVEI_OPEN_HIGHSPEED = 9;

	public const int SYSSAVEI_TROPHY = 10;

	public const int SYSSAVEI_AUTO1_DATE = 11;

	public const int SYSSAVEI_AUTO2_DATE = 12;

	public const int SYSSAVEI_SCREEN_ORIENTATION = 13;

	public const int SYSSAVEI_CURRENCY = 14;

	public const int SYSSAVEI_PADMODE = 15;

	public const int SYSSAVEI_REVIEW = 16;

	public const int SYSSAVEI_END = 17;

	public static readonly int[] defSysSaveI_;

	public const int SYSSAVEL_HIGHSCORE = 0;

	public const int SYSSAVEL_NET_HIGHSCORE = 1;

	public const int SYSSAVEL_MONEY_HIGHSCORE = 2;

	public const int SYSSAVEL_MONEY_NET_HIGHSCORE = 3;

	public const int SYSSAVEL_END = 4;

	public static readonly long[] defSysSaveL_;

	public const int SYSSAVE_FLAG_RES_DOWNLOADED = 1;

	public const int SYSSAVES_HIGHSCORE_NAME = 0;

	public const int SYSSAVES_MONEY_HIGHSCORE_NAME = 1;

	public const int SYSSAVES_SAVE1_NAME = 2;

	public const int SYSSAVES_SAVE2_NAME = 3;

	public const int SYSSAVES_SAVE1_MONEY = 4;

	public const int SYSSAVES_SAVE2_MONEY = 5;

	public const int SYSSAVES_AUTO1_NAME = 6;

	public const int SYSSAVES_AUTO2_NAME = 7;

	public const int SYSSAVES_AUTO1_MONEY = 8;

	public const int SYSSAVES_AUTO2_MONEY = 9;

	public const int SYSSAVES_ERROR = 10;

	public const int SYSSAVES_ERROR_MATCH = 11;

	public const int SYSSAVES_END = 12;

	public static readonly string[] defSysSaveS_;

	public const int SYSSAVEB_TENANT_LV = 0;

	public const int SYSSAVEB_JOB_STATE = 1;

	public const int SYSSAVEB_CHARA_PARAM = 2;

	public const int SYSSAVEB_KAIROAD = 3;

	public const int SYSSAVEB_END = 4;

	public static readonly byte[][] defSysSaveB_;

	public Property sysSave_;

	public const int DATA_CHIP = 0;

	public const int DATA_EVENT = 1;

	public const int DATA_TALK = 2;

	public const int DATA_FURNITURE = 3;

	public const int DATA_FURNITURESET = 4;

	public const int SAVEP_EVENT_NUM = 0;

	public const int SAVEP_EVENT_NUM1 = 1;

	public const int SAVEP_EVENT_NUM2 = 2;

	public const int SAVEP_END = 3;

	public static readonly Property[] defSaveP_;

	public const int SAVEI_SAVEVER = 0;

	public const int SAVEI_YEAR = 1;

	public const int SAVEI_MONTH = 2;

	public const int SAVEI_WEEK = 3;

	public const int SAVEI_TIME = 4;

	public const int SAVEI_TIME_OLD = 5;

	public const int SAVEI_GAMESEC = 6;

	public const int SAVEI_CUSTOMER_INSTORE = 7;

	public const int SAVEI_FLAG = 8;

	public const int SAVEI_RIDE_TALK_CHARA = 9;

	public const int SAVEI_MAIN_BGM_GRADE = 10;

	public const int SAVEI_REPORT = 11;

	public const int SAVEI_QUALITY = 12;

	public const int SAVEI_GAME_SPEED = 13;

	public const int SAVEI_ENDING = 14;

	public const int SAVEI_SAVEDATA_VERSION = 15;

	public const int SAVEI_END = 16;

	public static readonly int[] defSaveI_;

	public const int FLAG_REPORTER = 1;

	public const int SAVEL_MONEY = 0;

	public const int SAVEL_PR = 1;

	public const int SAVEL_VTR = 2;

	public const int SAVEL_END = 3;

	public static readonly long[] defSaveL_;

	public const int SAVES_NAME = 0;

	public const int SAVES_END = 1;

	public static readonly string[] defSaveS_;

	public const int SAVEB_DELAY_EVENTS = 0;

	public const int SAVEB_ACCESSORY = 1;

	public const int SAVEB_ARMOUR = 2;

	public const int SAVEB_ASEVENT = 3;

	public const int SAVEB_CHARADATA = 4;

	public const int SAVEB_ITEM = 5;

	public const int SAVEB_JOB = 6;

	public const int SAVEB_MPOTRECIPE = 7;

	public const int SAVEB_MONSTER = 8;

	public const int SAVEB_POPULARBONUS = 9;

	public const int SAVEB_QUEST = 10;

	public const int SAVEB_RANKUPTERM = 11;

	public const int SAVEB_TENANTDATA = 12;

	public const int SAVEB_WEAPON = 13;

	public const int SAVEB_CAMERA = 14;

	public const int SAVEB_CHARA_HUMAN = 15;

	public const int SAVEB_CHARA_MONSTER = 16;

	public const int SAVEB_ITEMOBJ = 17;

	public const int SAVEB_MAA = 18;

	public const int SAVEB_MOBJ = 19;

	public const int SAVEB_QUESTOBJ = 20;

	public const int SAVEB_USERDATA = 21;

	public const int SAVEB_TENANT_BASE = 22;

	public const int SAVEB_MAP = 23;

	public const int SAVEB_TENANT = 24;

	public const int SAVEB_END = 25;

	public static readonly byte[][] defSaveB_;

	public Property save_;

	public const int WEEK_SECOND = 10800;

	public static int DAY_SECOND1;

	public static int FRAME_TIME1;

	public const int ONE_DAY_WEEK = 4;

	public const int POPUP_ASSIST = 0;

	public Vector popupMessages_;

	public Vector popupScriptBuffer_;

	public static string[] talks_;

	public const int SYSMSG_TABLESET = 0;

	public const int SYSMSG_TABLESET_SAME = 1;

	public const int SYSMSG_CLERK_TORESTROOM = 2;

	public const int SYSMSG_SET_GOING = 3;

	public int[] newsTypes_;

	public string[] newsTitles_;

	public string[] newsTexts_;

	public const int CHIP_KOUZI = 0;

	public const int CHIP_GROUND = 4;

	public const int CHIP_LOBBY_OUTCOUNTER = 38;

	public const int CHIP_LOBBY_CORRIDOR = 39;

	public const int CHIP_LOBBY_INCOUNTER = 40;

	public const int CHIP_LOBBY_ENTRANCE = 41;

	public ResourceManager resChip_;

	public ResourceManager resChipSeason_;

	public int loadedChipResourceSeason_;

	public const int EFF_DAMAGE = 0;

	public const int EFF_DAMAGE2 = 1;

	public const int EFF_GETMONEY = 2;

	public const int EFF_GETMONEY_MONSTER = 3;

	public const int EFF_COIN = 4;

	public const int EFF_MAGICSTART = 5;

	public const int EFF_EXPLOSION = 6;

	public const int EFF_RECOVER1 = 7;

	public const int EFF_RECOVER2 = 8;

	public const int EFF_SATSMOKE = 9;

	public const int EFF_SATSMOKE_DEST = 10;

	public const int EFF_CHARGE = 11;

	public const int EFF_DROPITEM = 12;

	public const int EFF_MAGIC_FIRE00 = 13;

	public const int EFF_MAGIC_FIRE01 = 14;

	public const int EFF_MAGIC_ICE00 = 15;

	public const int EFF_MAGIC_ICE01 = 16;

	public const int EFF_MAGIC_LIGHTING00 = 17;

	public const int EFF_MAGIC_LIGHTING01 = 18;

	public const int EFF_MAGIC = 19;

	public const int EFF_SATSMOKE01 = 20;

	public const int EFF_SATSMOKE02 = 21;

	public const int EFF_SATSMOKE03 = 22;

	public const int EFF_TENANT_OPEN = 23;

	public const int EFF_TOWNPP = 24;

	public const int EFF_MAX = 25;

	public Vector effect_;

	public Vector effectMagicAddList_;

	public static int[][][] EFPOS_DATA;

	public static readonly int[] EFF_DAMAGE_DIS_Y;

	public const int EFF_DAMAGE_TIME = 12;

	public static readonly int[] EFF_DAMAGE2_DIS_Y;

	public static readonly int[] EFF_DAMAGE2_TIME;

	public static readonly int[] EFF_GETMONEY_DIS_Y;

	public static readonly int[] EFF_GETMONEY_TIME;

	public static readonly int[] EFF_GETMONEYMONSTER_DIS_Y;

	public static readonly int[] EFF_GETMONEYMONSTER_TIME;

	public static readonly int[] EFF_COIN_DIS_Y;

	public static readonly int[] EFF_COIN_TIME;

	public static readonly int[] EFF_MAGICSTART_TIME;

	public static readonly int[] EFF_MAGICSTART_SEBF;

	public static readonly int[] EFF_EXPLOSION_TIME;

	public static readonly int[] EFF_RECOVER1_TIME;

	public static readonly int[] EFF_RECOVER2_TIME;

	public static readonly int[][] EFF_RECOVER1_POS;

	public static readonly int[][] EFF_RECOVER2_POS;

	public static readonly int[] EFF_RECOVER2_SEBF;

	public static readonly int[] EFF_SATSMOKE_TIME;

	public static readonly int[] EFF_SATSMOKE_SEBF;

	public static readonly int[] EFF_SATSMOKEDEST_TIME;

	public const int EFF_CHARGE_TIME = 5;

	public static readonly int[] EFF_DROPITEM_TIME;

	public static readonly int[] EFF_TENANT_OPEN_TIME;

	public static readonly int[] EFF_TOWNPP_DIS_Y;

	public static readonly int[] EFF_TOWNPP_TIME;

	public static readonly int[][] EF_MAGIC_RESLIST;

	public static readonly string[] EF_MAGIC_NAME;

	public const int HM_STOP = 0;

	public const int HM_MOVE = 1;

	public const int EFMD_X = 0;

	public const int EFMD_Y = 1;

	public const int EFMD_FRAME = 2;

	public const int EFMD_HMOVE = 3;

	public const int EFMD_TIME = 4;

	public static readonly int[][][] EF_MAGIC_DATA;

	public string[] manualTexts_;

	public int offSeason_;

	public int offYear_;

	public int offMonth_;

	public int offWeek_;

	public int offHour_;

	public int offSec_;

	public long offMoney_;

	public int offWeatherAlpha_;

	public int offScore1_;

	public int offScore2_;

	private int[] tmpInt4_;

	public EventData[] eventData_;

	public int[] eventNum_;

	public Vector delayEvents_;

	public const int EVENT_NEWGAME = 0;

	public const int EVENT_TEST_EVENTMSG1 = 1;

	public const int EVENT_TEST_EVENTMSG2 = 2;

	public const int EVENT_ED_1 = 3;

	public const int EVENT_ED_HIGHSCORE_1 = 4;

	public const int EVENT_ED_HIGHSCORE_2 = 5;

	public const int EVENT_ED_2 = 6;

	public const int EVENT_INTRODUCTION = 7;

	public const int EVENT_DUNGEON_GATHEREND = 8;

	public const int EVENT_DUNGEON_FIRST_GATHEREND = 9;

	public const int EVENT_SHOP_ALWAYS = 10;

	public const int EVENT_NONE_MONEY = 11;

	public const int EVENT_NONE_TOWNPOINT = 12;

	public const int EVENT_SHOP_NONE = 13;

	public const int EVENT_SHOP_NONE_SELL = 14;

	public const int EVENT_ITEM_NONE = 15;

	public const int EVENT_RESIDENT_NONE = 16;

	public const int EVENT_TENANT_NONE = 17;

	public const int EVENT_MPOT_POINTSHORT = 18;

	public const int EVENT_MPOT_MATERIALOVER = 19;

	public const int EVENT_COMMON_JOB = 20;

	public const int EVENT_MEDAL_START = 21;

	public const int EVENT_MEDAL_NONE = 22;

	public const int EVENT_MEDAL_EXIST = 23;

	public const int EVENT_MEDAL_GET1 = 24;

	public const int EVENT_MEDAL_GET2 = 25;

	public const int EVENT_MEDAL_CENEMONY = 26;

	public const int EVENT_MEDAL_SHORT = 27;

	public const int EVENT_DUNGEON_FINISH = 28;

	public const int EVENT_DUNGEON_NUM0 = 29;

	public const int EVENT_DUNGEON_DISCOVER = 30;

	public const int EVENT_DUNGEON_LETSGO = 31;

	public const int EVENT_MYHOME_NEED = 32;

	public const int EVENT_MYHOME_GLAD = 33;

	public const int EVENT_MYHOME_GLAD2 = 34;

	public const int EVENT_RANKUP_NEWS = 35;

	public const int EVENT_RANKUP_ACHIEVE = 36;

	public const int EVENT_RANKUP_ACHIEVE_ONESELF = 37;

	public const int EVENT_RANKUP_YET = 38;

	public const int EVENT_RANKUP_YET_REST1 = 39;

	public const int EVENT_RANKUP_AFTER_ACHIEVE = 40;

	public const int EVENT_RANKUP_NEXT = 41;

	public const int EVENT_RANKUP_AFTER_ACHIEVE_AWARD1 = 42;

	public const int EVENT_RANKUP_AFTER_ACHIEVE_AWARD_LAST = 46;

	public const int EVENT_RANKUP_AFTER_ACHIEVE_LAST = 47;

	public const int EVENT_RANKUP_MAX = 48;

	public const int EVENT_ASEVENT_NUM0 = 49;

	public const int EVENT_ASEVENT_SEASONEND = 50;

	public const int EVENT_ADVERTISE_NUM0 = 51;

	public const int EVENT_ASEVENT_GENERIC_MSG = 52;

	public const int EVENT_RANKUP1 = 53;

	public const int EVENT_TOWNPULAR_STOCK = 58;

	public const int EVENT_FIRST_QUEST_DUNGEON = 59;

	public const int EVENT_FIRST_QUEST_MONSTER = 60;

	public const int EVENT_FIRST_ASEVENT_DISCOVER = 61;

	public const int EVENT_QUEST_SELECTING = 62;

	public const int EVENT_QUEST_JOIN_NOT = 63;

	public const int EVENT_QUEST_JOIN_ADD = 64;

	public const int EVENT_QUEST_CONTINUE = 65;

	public const int EVENT_CHARA_ARRIVE = 66;

	public const int EVENT_TEST_NEWS = 72;

	public const int EVENT_TENANT_ASE_SCHOOL = 73;

	public const int EVENT_TENANT_ASE_MAGIC = 74;

	public const int EVENT_TENANT_ASE_MUSEUM = 75;

	public const int EVENT_TENANT_ASE_CIRCUS = 76;

	public const int EVENT_QUEST_QUIT = 80;

	public const int EVENT_FIRST_TENANT_RESIDENT = 81;

	public const int EVENT_FIRST_RESIDENT = 82;

	public const int EVENT_TENANTRESIDENT_NONE = 83;

	public const int EVENT_FIRST_TENANT_WEAPON = 84;

	public const int EVENT_FIRST_TENANT_ARMOUR = 85;

	public const int EVENT_FIRST_TENANT_ACCESSORY = 86;

	public const int EVENT_FIRST_TENANT_INN = 87;

	public const int EVENT_TOWONPOPULAR = 88;

	public const int EVENT_FIRST_CHARA = 89;

	public const int EVENT_FIRST_BATTLE = 90;

	public const int EVENT_FIRST_BATTLE_END = 91;

	public const int EVENT_FIRST_DUNGEON_END = 92;

	public const int EVENT_HOPE_MYHOME1 = 93;

	public const int EVENT_HOPE_MYHOME2 = 94;

	public const int EVENT_HOPE_MYHOME3 = 95;

	public const int EVENT_HOPE_MYHOME4 = 96;

	public const int EVENT_FIRST_SHOP = 97;

	public const int EVENT_FIRST_PRESENT = 98;

	public const int EVENT_FIRST_PRESENTSELECT = 99;

	public const int EVENT_FIRST_ASEVENT = 100;

	public const int EVENT_FIRST_MPOT = 101;

	public const int EVENT_ASEVENT_EXMPOT1 = 102;

	public const int EVENT_ASEVENT_EXMPOT2 = 103;

	public const int EVENT_MPOT_INTRODUCE = 104;

	public const int EVENT_FIRST_MPOT_AFTERITEM = 105;

	public const int EVENT_MPOT_PREGETRECIPE = 106;

	public const int EVENT_MPOT_CREATE = 107;

	public const int EVENT_MEDAL_GET = 108;

	public const int EVENT_FIRST_LVUP = 109;

	public const int EVENT_FIRST_WEAPON = 110;

	public const int EVENT_FIRST_CHARAINFO = 111;

	public const int EVENT_FIRST_JOBCHANGE = 112;

	public const int EVENT_FIRST_NEWJOB = 113;

	public const int EVENT_FIRST_BUILDWINDOW = 114;

	public const int EVENT_FIRST_NOTGOTHROUGH = 115;

	public const int EVENT_FIRST_AURA = 116;

	public const int EVENT_FIRST_BUILD_RESIDENT = 117;

	public const int EVENT_FIRST_BUILD_MYHOME = 118;

	public const int EVENT_FIRST_LVMAX_JOBCHANGE = 119;

	public const int EVENT_SHOP_OPEN1 = 120;

	public const int EVENT_SHOP_OPEN2 = 121;

	public const int EVENT_MYHOME_TAX1 = 122;

	public const int EVENT_MYHOME_TAX2 = 123;

	public const int EVENT_TOWNPOPULAR100 = 124;

	public const int EVENT_TP_LOCKOFF = 125;

	public const int EVENT_QUEST_FINISH2 = 126;

	public const int EVENT_ADD_SHOPITEM = 127;

	public const int EVENT_ADD_SHOP = 128;

	public const int EVENT_CHARA_COME = 129;

	public const int EVENT_FIRST_TOWNSPRED = 130;

	public const int EVENT_FIRST_DOWN5OVER = 131;

	public const int EVENT_QUESTDISCOVER_DUNGEON = 132;

	public const int EVENT_QUESTDISCOVER_MONSTER = 133;

	public const int EVENT_QUESTDISCOVER_BOSS = 134;

	public const int EVENT_DESTRUCT_MYHOME1 = 135;

	public const int EVENT_DESTRUCT_MYHOME2 = 136;

	public const int EVENT_CHARA_NOT_INTOWN = 137;

	public const int EVENT_BOSS_APPEAR = 138;

	public const int EVENT_BOSS_APPEAR_MCOMMENT = 139;

	public const int EVENT_BOSS_DIE1 = 145;

	public const int EVENT_BOSS_DIE2 = 146;

	public const int EVENT_BOSS_DIE3 = 147;

	public const int EVENT_BOSS_DIE4 = 148;

	public const int EVENT_BOSS_DIE5 = 149;

	public const int EVENT_BOSS_DIE6 = 150;

	public const int EVENT_ITEM_EXPLAIN = 151;

	public const int EVENT_BOSS_DIE_AWARD = 152;

	public const int EVENT_POPULARBONUS_DELAY = 153;

	public const int EVENT_RANKUP_EXPLAIN = 154;

	public const int EVENT_MONEY_MINUS = 161;

	public const int EVENT_QUEST_QUIT_MSG = 162;

	public const int EVENT_LET_BUILDTENANT = 163;

	public const int EVENT_MONEY_MINUS_ITEM20 = 164;

	public const int EVENT_BOSS_2LAPS = 165;

	public const int EVENT_BOSS_LAPS_LAST = 166;

	public const int EVENT_MANYMONSTER_ADD_RETURN = 167;

	public const int EVENT_DUNGEON_ONLY_TRESURE1 = 168;

	public const int EVENT_DUNGEON_ONLY_TRESURE2 = 169;

	public const int EVENT_DUNGEON_ONLY_MONSTER1 = 170;

	public const int EVENT_DUNGEON_ONLY_MONSTER2 = 171;

	public const int EVENT_NEWS_FIRST = 200;

	public const int EVENT_NEWS_FIRST_DUNGEON = 201;

	public const int EVENT_NEWS_FIRST_MYHOME = 202;

	public const int EVENT_NEWS_ALL_MYHOME = 203;

	public const int EVENT_NEWS_FIRST_PUTUP = 204;

	public const int EVENT_NEWS_FIRST_MONSTER = 205;

	public const int EVENT_NEWS_RANKUP1 = 206;

	public const int EVENT_NEWS_RANKUP2 = 207;

	public const int EVENT_NEWS_RANKUP3 = 208;

	public const int EVENT_NEWS_RANKUP4 = 209;

	public const int EVENT_NEWS_RANKUP5 = 210;

	public const int EVENT_NEWS_BUILD_SORD = 211;

	public const int EVENT_NEWS_BUILD_MAGIC = 212;

	public const int EVENT_NEWS_BUILD_SWEET = 213;

	public const int EVENT_NEWS_BUILD_CASINO = 214;

	public const int EVENT_NEWS_BUILD_MUSEUM = 215;

	public const int EVENT_NEWS_GSORD = 216;

	public const int EVENT_NEWS_DIE_DOSUKOI = 217;

	public const int EVENT_NEWS_FIRST_MAGIC = 218;

	public const int EVENT_NEWS_FIRST_MPOT = 219;

	public const int EVENT_NEWS_POPULAR1000 = 220;

	public const int EVENT_NEWS_POPULAR3000 = 221;

	public const int EVENT_NEWS_POPULAR5000 = 222;

	public const int EVENT_NEWS_POPULAR10000 = 223;

	public const int EVENT_NEWS_POPULAR20000 = 224;

	public const int EVENT_TRA_NOTSETP = 10;

	public const int EVENT_MEM_NOTP = 11;

	public const int EVENT_TRA_NOTTRAP = 12;

	public const int EVENT_FAN_NOTFANP = 13;

	public const int EVENT_NOT_MONEY = 14;

	public const int EVENT_JOININNG_LEAGUE = 18;

	public const int EVENT_JOININIG_QUEST = 19;

	public const int EVENT_LEAGUE_AMA1 = 50;

	public const int EVENT_LEAGUE_REG1 = 51;

	public const int EVENT_LEAGUE_PRO1 = 52;

	public const int EVENT_LEAGUE_WOR1 = 53;

	public const int EVENT_LEAGUE_KAI1 = 54;

	public const int EVENT_LEAGUE_AMA2 = 55;

	public const int EVENT_LEAGUE_REG2 = 56;

	public const int EVENT_LEAGUE_PRO2 = 57;

	public const int EVENT_LEAGUE_WOR2 = 58;

	public const int EVENT_LEAGUE_KAI2 = 59;

	public const int EVENT_EDIT_F_COMMENT1 = 70;

	public const int EVENT_EDIT_F_COMMENT2 = 71;

	public const int EVENT_EDIT_F_COMMENT3 = 72;

	public const int EVENT_TRADE_COMMENT = 73;

	public const int EVENT_SPONSOR_SCCESS = 91;

	public const int EVENT_SPONSOR_FAIL = 92;

	public const int EVENT_SPONSOR_NOW = 93;

	public const int EVENT_TEST_SCRIPT = 100;

	public const int EVENT_TEST_RANK = 101;

	public const int EVENT_HUMAN_RESOURCE = 110;

	public const int EVENT_HR_SVISOR = 111;

	public const int EVENT_HR_SVISOR_SELECT = 112;

	public const int EVENT_HR_SVISOR_UPDATE = 113;

	public const int EVENT_HR_SVISOR_CONTINUE = 114;

	public const int EVENT_DIS_PLAYER_REPORT = 115;

	public const int EVENT_DIS_PLAYER_UPDATE = 116;

	public const int EVENT_DIS_PLAYER_SELECT = 117;

	public const int EVENT_DIS_PLAYER_M1 = 118;

	public const int EVENT_DIS_PLAYER_M2 = 119;

	public const int EVENT_DIS_PLAYER_M3 = 120;

	public const int EVENT_DIS_PLAYER_ELEVEN = 121;

	public const int EVENT_TRADE_FAIL = 122;

	public const int EVENT_TRADE_SELECT = 123;

	public const int EVENT_TRADE_LIST0 = 124;

	public const int EVENT_TENANT_BUILDLIST = 125;

	public const int EVENT_TENANT_STREN_ING = 126;

	public const int EVENT_FANACT_ACTIVE = 127;

	public const int EVENT_LEAGUE_SELECT = 128;

	public const int EVENT_LEAGUE_GO_NORMAL = 129;

	public const int EVENT_LEAGUE_GO_LAST = 130;

	public const int EVENT_LEAGUE_GO_LAST2 = 131;

	public const int EVENT_QUEST_SELECT = 132;

	public const int EVENT_QUEST_GO_NORMAL = 133;

	public const int EVENT_QUEST_WIN = 134;

	public const int EVENT_QUEST_DRAW = 135;

	public const int EVENT_QM_LOSE = 136;

	public const int EVENT_QM_LOSE2 = 137;

	public const int EVENT_GAME_INIT_GOAL = 138;

	public const int EVENT_GAME_INIT_MODELONGBALL = 139;

	public const int EVENT_GAME_INIT_MODEDRIBBLE = 140;

	public const int EVENT_CHANGE_TICKET = 141;

	public const int EVENT_SVISOR_LVUP = 142;

	public const int EVENT_EMPLOY_MAX = 143;

	public const int EVENT_SPONSOR_CONSTRUCT = 144;

	public const int EVENT_FADE_OUT = 145;

	public const int EVENT_FADE_IN = 146;

	public const int EVENT_TRAINING_INIT = 147;

	public const int EVENT_TRAINING_CHANGE = 148;

	public const int EVENT_TRA_CH_NORMAL = 149;

	public const int EVENT_TRA_CH_TRAINING = 150;

	public const int EVENT_TRA_CH_TENANT = 151;

	public const int EVENT_MATCH_NOTJOIN = 152;

	public const int EVENT_INIT_MATCH_LATE = 153;

	public const int EVENT_INIT_SELECT_TRADE = 154;

	public const int EVENT_INIT_SELECT_SPONSOR = 155;

	public const int EVENT_INIT_GO_MATCH = 156;

	public const int EVENT_INIT_SELECT_VACANT = 157;

	public const int EVENT_INIT_SELECT_TRA_TOP = 158;

	public const int EVENT_INIT_SELECT_TRAINING = 159;

	public const int EVENT_INIT_SELECT_TEAMEDIT = 160;

	public const int EVENT_INIT_SELECT_FORMATION = 161;

	public const int EVENT_INIT_SELECT_STAMEM = 162;

	public const int EVENT_INIT_SELECT_MEMINFO = 163;

	public const int EVENT_INIT_SELECT_TENANTSTREN = 164;

	public const int EVENT_INIT_SELECT_FANACT = 165;

	public const int EVENT_INIT_YEAREND_SVISOR = 166;

	public const int EVENT_INIT_LEAGUE_REGION = 167;

	public const int EVENT_INIT_LEAGUE_PRO = 168;

	public const int EVENT_INIT_LEAGUE_WORLD = 169;

	public const int EVENT_INIT_LEAGUE_KAIRO = 170;

	public const int EVENT_INIT_TENANT_GOODS = 171;

	public const int EVENT_INIT_AURAMAX = 172;

	public const int EVENT_INIT_TRADE_SUCCESS = 173;

	public const int EVENT_INIT_LEAGUE_SELECT_AMA = 174;

	public const int EVENT_NOT_SELECT_CLUB = 175;

	public const int EVENT_INIT_LEAGUEMATCH = 176;

	public const int EVENT_INIT_ASSISTMAX = 177;

	public const int EVENT_FANACT_HANDSHAKE = 178;

	public const int EVENT_FANACT_SIGN = 179;

	public const int EVENT_FANACT_SOCCER = 180;

	public const int EVENT_FANACT_COACH = 181;

	public const int EVENT_FANACT_TOURS = 182;

	public const int EVENT_FANACT_MAINTENANCE = 183;

	public const int EVENT_TSTREN_TAREA_LVUP1 = 184;

	public const int EVENT_TSTREN_TAREA_LVUP2 = 185;

	public const int EVENT_TSTREN_TAREA_SPRED = 186;

	public const int EVENT_TSTREN_STADIUM1 = 187;

	public const int EVENT_TSTREN_STADIUM2 = 188;

	public const int EVENT_INIT_PPARAM_1000 = 189;

	public const int EVENT_SELECT_HISTORY_NOTACHI = 190;

	public const int EVENT_163 = 191;

	public const int EVENT_164 = 184;

	public const int EVENT_165 = 184;

	public const int EVENT_166 = 184;

	public const int EVENT_167 = 184;

	public const int EVENT_168 = 184;

	public const int EVENT_169 = 184;

	public const int EVENT_170 = 184;

	public const int EVENT_171 = 184;

	public const int EVENT_172 = 184;

	public const int EVENT_173 = 184;

	public const int EVENT_174 = 184;

	public const int EVENT_175 = 184;

	public string[] eventMsgs_;

	public const int CTASK_CHARA = 0;

	public const int CTASK_REPEATER = 1;

	public const int CTASK_WAIT = 2;

	public const int CTASK_END = 3;

	public static int currentSaveSlot_;

	public const int CHARA_MINAKO = 0;

	public const int CHARA_REPORTER = 1;

	public const int CHARA_WAITRESS = 2;

	public const int CHARA_ARCHITECT = 3;

	public const int CHARA_CUSTOMER_START = 4;

	public const int NODE_COST = 0;

	public const int NODE_HCOST = 1;

	public const int NODE_X = 2;

	public const int NODE_Y = 3;

	public const int NODE_FROM_X = 4;

	public const int NODE_FROM_Y = 5;

	public const int NODE_FIX = 6;

	public const int NODE_QUEUE = 7;

	public const int NODE_END = 8;

	public string platform_;

	public bool alphaRectPossible_;

	public int scriptArgCharacter_;

	public const int ENDING_YEAR = 16;

	public const int STAY_WEEK = 2;

	public static readonly int[][] DIRECT1;

	public static readonly int[][] DIRECT2;

	public static readonly int[][] DIRECT3;

	public const int EVA_MAX = 1000;

	public const int GAMEEVA_MAX = 100;

	public const int GOBJTYPE_PLAYER = 0;

	public const int GOBJTYPE_MONSTER = 1;

	public const int GOBJTYPE_PLAYER_USERMODE = 2;

	public const int GOBJTYPE_MAPCHIP = 3;

	public const int GOBJTYPE_MAPCHIP_IMG = 4;

	public const int GOBJTYPE_MAPOBJECT = 5;

	public const int GOBJTYPE_COM_SEB = 6;

	public const int GOBJTYPE_COM2_IMG = 7;

	public const int GOBJTYPE_BALL = 8;

	public const int GOBJTYPE_TENANT_USE = 9;

	public const int GOBJTYPE_WEAPON_SEB = 10;

	public const int GOBJTYPE_WEAPON_ARROW = 11;

	public const int GOBJTYPE_EFFECT_SEB = 12;

	public const int GOBJTYPE_FUKIDASHI = 13;

	public const int GOBJTYPE_DUNGEON_SELECT = 14;

	public const int GOBJTYPE_TRESURE = 15;

	public const int GOBJTYPE_MAPCHIP_COLOR = 16;

	public const int GOBJTYPEBITS_ALL = 65535;

	public const int GOBJP_TYPE = 0;

	public const int GOBJP_ID = 1;

	public const int GOBJP_DEPTH = 2;

	public const int GOBJP_IMG = 3;

	public const int GOBJP_SEB = 4;

	public const int GOBJP_FRAME = 5;

	public const int GOBJP_X = 6;

	public const int GOBJP_Y = 7;

	public const int GOBJP_DARK = 8;

	public const int GOBJP_LAYER = 9;

	public const int GOBJP_END = 10;

	public const int GAMEOBJECT_POOL_MAX = 1024;

	public int gameObjectPoolIndex_;

	public int[][] gameObjectPool_;

	public const int ZSORT_PADDING = 120;

	public const int ZSORT_OBJECT_MAX = 960;

	public const int MAX_Z_PARALLEL = 10;

	public int zsortObjectStart_;

	public int zsortObjectLast_;

	public byte[] zsortObjectCount_;

	public int[][] zsortObjects_;

	public static int FLG_FUKIDASHI_DISP;

	public static int FLG_NYUUKIN;

	public static int FLG_SHOPPING_BAG;

	public static int NUM_MOVESEARCH;

	public static long TIME_MOVESEARCH;

	public static int ROOPCNT_MOVESEARCH;

	private int[] screen_pos;

	private int[] camera_pos;

	public Camera camera;

	public Map map_;

	public Mapchip[][] mapchip_;

	public Vector humans_;

	public Vector monsters_;

	public Vector monsterAppearAreas_;

	public Vector missibleObjs_;

	public Vector itemObjs_;

	public Vector quests_;

	public TenantData[] tenantData_;

	public MapchipData[] mapchipData_;

	public WeaponData[] weaponData_;

	public JobData[] jobData_;

	public CharacterData[] characterData_;

	public MonsterData[] monsterData_;

	public AsEventData[] asEventData_;

	public ItemData[] itemData_;

	public ArmourData[] armourData_;

	public AccessoryData[] accessoryData_;

	public RankUpTerm[] rankUpTerm_;

	public PopularBonus[] popularBonus_;

	public QuestData[] questData_;

	public MagicPotRecipe[] magicPotRecipe_;

	public static string[] resourceString;

	public const int ERRMSG_LICENSE_00 = 0;

	public const int ERRMSG_LICENSE_01 = 1;

	public const int ERRMSG_LICENSE_02 = 2;

	public const int ERRMSG_LICENSE_03 = 3;

	public const int ERRMSG_LICENSE_04 = 4;

	public const int ERRMSG_LICENSE_05 = 5;

	public const int ERRMSG_LICENSE_CH = 6;

	public const int ERRMSG_LICENSE_ERROR = 7;

	public bool commonFramesUpdate_;

	public static string STEAM_DEV_URL;

	public int saveLine_;

	private int[] ef_cpos;

	private const int SENDSTATE_WAIT = 0;

	private const int SENDSTATE_CONNECTING = 1;

	private int sendState_;

	private int[] rotatePoint_tmp;

	private Image imgOutline1_;

	private Graphics graOutline1_;

	private Image imgOutline2_;

	private Graphics graOutline2_;

	public const int FILL_MARGIN_W = 4;

	public const int FILL_MARGIN_H = 1;

	private int[] drawCommand_tmp;

	private int[] getEvenlyDivisionArea_tmp_;

	public const int STEP_X = 30;

	public const int STEP_Y = 15;

	public const int SIZE_W = 60;

	public const int SIZE_H = 29;

	public int settleX_;

	public int settleY_;

	public StringBuilder sb_;

	public const int POPUP_BASETIME = 80;

	private int[] drawPopupMessage_heights;

	private string temp_str;

	public const int PARAM_MA1 = 10;

	public const int PARAM_MA2 = 7;

	private int[] ICON_EP_LEN;

	private int[] draw_helpMessage_tmp1;

	public static int TROPHY_KAIROKUN;

	public static int TROPHY_GAMECLEAR;

	public static int TROPHY_CASTLE;

	public static int TROPHY_MANYGUESTS;

	public static int TROPHY_EXTENDMAX;

	public static int TROPHY_MYHOME;

	public static int TROPHY_MANYGUESTS_16;

	public static int TROPHY_MANYGUESTS_12;

	public static int TROPHY_MANYGUESTS_8;

	public static int TROPHY_MANYGUESTS_4;

	public static int TROPHY_END;

	public static AppData GetInstance()
	{
		return null;
	}

	private void Init()
	{
	}

	private string GetCgiUrl(int cgiId)
	{
		return null;
	}

	public byte[][] PhpDlFile(string dir, string file)
	{
		return null;
	}

	public byte[] CgiRegist(string cm, string r)
	{
		return null;
	}

	public string CgiRegistURL(string cm, string r)
	{
		return null;
	}

	public byte[] CgiRegistScore(string m, string s, string r)
	{
		return null;
	}

	public string CgiRegistScoreURL(string m, string s, string r)
	{
		return null;
	}

	public byte[] CgiGetScore(string m)
	{
		return null;
	}

	public string CgiGetScoreURL(string m)
	{
		return null;
	}

	public byte[] CgiRanking(string m, string r, string p)
	{
		return null;
	}

	public string CgiRankingURL(string m, string r, string p)
	{
		return null;
	}

	public static string MakeQuery(string query, string param)
	{
		return null;
	}

	public bool IsPushSoftLabel(int softlabel)
	{
		return false;
	}

	public bool IsPushStateSoftLabel(int softlabel)
	{
		return false;
	}

	public bool IsPushSoftLabel(int softlabel, int key)
	{
		return false;
	}

	public static int Clamp(int val, int min, int max)
	{
		return 0;
	}

	public static float Clamp(float val, float min, float max)
	{
		return 0f;
	}

	public static long Clamp(long val, long min, long max)
	{
		return 0L;
	}

	public static int ClampMin(int val, int min)
	{
		return 0;
	}

	public static int ClampMax(int val, int max)
	{
		return 0;
	}

	public static long ClampMin(long val, long min)
	{
		return 0L;
	}

	public static long ClampMax(long val, long max)
	{
		return 0L;
	}

	public static int Max(int v1, int v2)
	{
		return 0;
	}

	public static int Min(int v1, int v2)
	{
		return 0;
	}

	public void InitSystemSaveData()
	{
	}

	public bool LoadSystem()
	{
		return false;
	}

	public void SaveSystem()
	{
	}

	public void NewGame(int slot, string name)
	{
	}

	public void SaveGame()
	{
	}

	public void SaveGame(bool auto)
	{
	}

	public void LoadGame(int slot)
	{
	}

	public void LoadGame(int slot, bool auto)
	{
	}

	public bool ChTenantHitTenant(Tenant t1, Tenant t2)
	{
		return false;
	}

	public void ChTenantMapchip()
	{
	}

	public void DrawWindow(Graphics g, int GWidth, int GHeight, int GTop, string T_S)
	{
	}

	public void DrawWindow(Graphics g, int GWidth, int GHeight, int GTop, string T_S, int off_y)
	{
	}

	public void DrawWindow2(Graphics g, int GWidth, int GHeight, int GTop)
	{
	}

	public void DrawWindow3(Graphics g, int dx, int dy, int GWidth, int GHeight)
	{
	}

	public void DrawBox_whiteConner(Graphics g, int BoxX1, int BoxY1, int BoxX2, int BoxY2)
	{
	}

	public void DrawBox(Graphics g, int BoxX1, int BoxY1, int BoxX2, int BoxY2)
	{
	}

	public void DrawBox(Graphics g, int BoxX1, int BoxY1, int BoxX2, int BoxY2, int mode)
	{
	}

	public void DrawBox2(Graphics g, int BoxX1, int BoxY1, int BoxX2, int BoxY2)
	{
	}

	public void DrawArcRect(Graphics g, int x, int y, int w, int h, int r)
	{
	}

	public void FillArcRect(Graphics g, int x, int y, int w, int h, int r)
	{
	}

	public void DrawFillArcRect(Graphics g, int x, int y, int w, int h, int r, int r0, int g0, int b0, int r1, int g1, int b1)
	{
	}

	public void Draw3DBox(Graphics g, int offset_x, int offset_y, int width, int height, int[][] colors)
	{
	}

	public bool IsTopForm(FormBase formBase)
	{
		return false;
	}

	public int DrawSeb(Graphics g, int x, int y, Seb seb, Image[] imgs, int frame, int w1000, int h1000)
	{
		return 0;
	}

	public int DrawSeb(Graphics g, int x, int y, Seb seb, Image[] imgs, int frame, int w1000, int h1000, int maxWidth, int maxHeight)
	{
		return 0;
	}

	public void DrawSeb(Graphics g, int x, int y, Seb seb, Image[] imgs, int frame, int ucnt)
	{
	}

	public void DrawSebV(Graphics g, int x, int y, Seb seb, Image[] imgs, int frame, int vcnt)
	{
	}

	public void DrawSeb(Graphics g, int x, int y, Seb seb, Image img, int frame)
	{
	}

	public void DrawSebScale(Graphics g, int x, int y, Seb seb, int frame, int width, int height)
	{
	}

	public void DrawSebReverse(Graphics g, int x, int y, Seb seb, int frame, Image[] imgs)
	{
	}

	public static bool ColRect(int x, int y, int left, int top, int right, int bottom)
	{
		return false;
	}

	public static bool ColRect(int left1, int top1, int right1, int bottom1, int left2, int top2, int right2, int bottom2)
	{
		return false;
	}

	public static bool ColRect(float left1, float top1, float right1, float bottom1, float left2, float top2, float right2, float bottom2)
	{
		return false;
	}

	public static string CommaSeparate(long value)
	{
		return null;
	}

	public int[] GetBRectSeb(Seb seb, int x, int y, int frame)
	{
		return null;
	}

	public void DrawVerticalScroll(Graphics g, int x, int y, int w, int h, int value, int maximum, int largeChange)
	{
	}

	public void DrawVerticalScroll2(Graphics g, int x, int y, int w, int h, int value, int maximum, int largeChange)
	{
	}

	public void DrawVerticalScroll2_page(Graphics g, int x, int y, int w, int h, int value, int maximum, int largeChange)
	{
	}

	public void DrawHorizontallScroll(Graphics g, int x, int y, int w, int h, int value, int maximum, int largeChange)
	{
	}

	public void DrawNumImage(Graphics g, int seb, string header, long value, string footer, int x, int y)
	{
	}

	public void DrawNumImage(Graphics g, int seb, string header, long value, string footer, int x, int y, int padding)
	{
	}

	public void DrawNumImage(Graphics g, int seb, long value, int x, int y, int padding, int anchor)
	{
	}

	public void DrawNumImage(Graphics g, int seb, long value, int x, int y)
	{
	}

	public void DrawNumImage(Graphics g, int seb, string header, long value, string footer, int x, int y, int padding, int anchor)
	{
	}

	public void DrawNumImageComma(Graphics g, int seb, long in_value, int x, int y, int padding, int comma_padding, int anchor)
	{
	}

	public void DrawNumImage_damage(Graphics g, int seb, long value, int x, int y, int padding, int cnt, int anchor)
	{
	}

	public bool Push(FormBase form)
	{
		return false;
	}

	public void AddEffectDamage(int sx, int sy, int value, int state)
	{
	}

	public void AddEffectDamage(int sx, int sy, int value, int state, int wait)
	{
	}

	public void AddEffectDamage2(int sx, int sy, int value, int state)
	{
	}

	public void AddEffectDamage2(int sx, int sy, int value, int state, int wait)
	{
	}

	public void AddEffectMagicStart(int sx, int sy)
	{
	}

	public void AddEffectMoneyUp(int sx, int sy, int value, int wait)
	{
	}

	public void AddEffectMoneyMonsterUp(int sx, int sy, int value, int wait)
	{
	}

	public void AddEffectCoin(int sx, int sy, int wait)
	{
	}

	public void AddEffectExplosion(int sx, int sy)
	{
	}

	public void AddEffectRecover1(int sx, int sy)
	{
	}

	public void AddEffectRecover2(int sx, int sy)
	{
	}

	public void AddEffectFire(int sx, int sy)
	{
	}

	public void AddEffectIce(int sx, int sy)
	{
	}

	public void AddEffectLighting(int sx, int sy)
	{
	}

	public void AddEffectSatSmoke(int sx, int sy)
	{
	}

	public void AddEffectSatSmokeDestruct(int wait, int sx, int sy)
	{
	}

	public void AddEffectCharge(int sx, int sy)
	{
	}

	public void AddEffectMagic(int efMagicIndex, int wait, int sx, int sy)
	{
	}

	public void AddEffectDropItem(int wait, int sx, int sy)
	{
	}

	public void AddEffectSatSmoke(int effId, int wait, int sx, int sy)
	{
	}

	public void AddEffectTenantOpen(int wait, int sx, int sy)
	{
	}

	public void AddEffectTownPP(int sx, int sy, int value, int state, int wait)
	{
	}

	public void DrawEffect(Graphics g)
	{
	}

	public void UpdateEffect()
	{
	}

	public void RemoveeEffect()
	{
	}

	public int GetSeason(int month)
	{
		return 0;
	}

	public int[] IntegerVectorToIntAry(Vector ary)
	{
		return null;
	}

	public void PlayBgmMain()
	{
	}

	public void PlayBgm(int bgm)
	{
	}

	public void StopBgm(int bgm)
	{
	}

	public void PlaySe(int se)
	{
	}

	public void PlayJingle(int jingle)
	{
	}

	public string GetHttpErrorText()
	{
		return null;
	}

	public bool ShowNews(int id, string arg)
	{
		return false;
	}

	public long GetHighScore()
	{
		return 0L;
	}

	public void SetHighScore(long score)
	{
	}

	public long GetNetHighScore()
	{
		return 0L;
	}

	public void SetNetHighScore(long score)
	{
	}

	public long GetMoneyHighScore()
	{
		return 0L;
	}

	public void SetMoneyHighScore(long score)
	{
	}

	public long GettMoneyNetHighScore()
	{
		return 0L;
	}

	public void SettMoneyNetHighScore(long score)
	{
	}

	public void SendSaveData(string text)
	{
	}

	public void SendSaveData(string text, bool scratchpad)
	{
	}

	public void SendSaveData(string text, int type)
	{
	}

	private void Draw()
	{
	}

	private void Post(string url, string file, string index, string date, byte[] data)
	{
	}

	public int DateToTime(int year, int month, int day, int time)
	{
		return 0;
	}

	public int DateToDays(int year, int month, int week)
	{
		return 0;
	}

	public void DrawIcon(Graphics g, int x, int y, int icon)
	{
	}

	public long AddMoney(int add, int recordId)
	{
		return 0L;
	}

	public long SubMoney(int sub, int recordId)
	{
		return 0L;
	}

	public bool ChPayMoney(int cost)
	{
		return false;
	}

	public int[] RotatePoint(int x, int y, int dir)
	{
		return null;
	}

	public void UpdatePassiveScript()
	{
	}

	public bool RemoveAllMenuForms()
	{
		return false;
	}

	public int[] GetNearNeighborNode(int[][][] nodeMap, int x, int y)
	{
		return null;
	}

	public int[] GetNearNeighborNode(int[][][] nodeMap, int x, int y, int[] priority)
	{
		return null;
	}

	public int[][] GetNeighborNodeList(int[][][] nodeMap, int x, int y)
	{
		return null;
	}

	public static int[] GetIntArray(string src)
	{
		return null;
	}

	public static int[][] GetInt2Array(string src)
	{
		return null;
	}

	public byte[] BooleanToByteArray(bool[] bools)
	{
		return null;
	}

	public bool[] SbyteArrayToBoolean(byte[] src)
	{
		return null;
	}

	public bool[] SbyteArrayToBoolean(byte[] src, int size)
	{
		return null;
	}

	public byte[] IntToByteArray(int[] ints)
	{
		return null;
	}

	public int[] SbyteArrayToInt(byte[] src)
	{
		return null;
	}

	public int[] SbyteArrayToInt(byte[] src, int size)
	{
		return null;
	}

	public int FrameToMilliSecond(int frame)
	{
		return 0;
	}

	public void DrawOutline(Graphics g, int x, int y, Seb seb, Image[] images, int frame, int lineWidth, int color)
	{
	}

	public void DrawOutline(Graphics g, int x, int y, Image img, int u, int v, int w, int h, int lineWidth, int color)
	{
	}

	public static bool CheckTimeZone(int time, int start, int end)
	{
		return false;
	}

	public void ResourceReDownload()
	{
	}

	public void DrawMeter(Graphics g, int x, int y, int value, int max, int scaleNum, bool reverse, int anchor)
	{
	}

	public void DrawMeter(Graphics g, int x, int y, int value, int max, int scaleNum, bool reverse, int anchor, int height)
	{
	}

	public int GetAllStock(int itemId)
	{
		return 0;
	}

	public int GetStockTotal(int[] stock)
	{
		return 0;
	}

	public static int SearchInteger(int[] array, int key)
	{
		return 0;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor, FormBase form, int frame)
	{
		return null;
	}

	public void DrawCommand(Graphics g, string str, int x, int y, int w, int anchor, bool active, bool cursor, FormBase form, int frame)
	{
	}

	public int GetMainBGM()
	{
		return 0;
	}

	public static void Gc()
	{
	}

	public static void Sort(int[] list)
	{
	}

	public int GetTime(int week, int time)
	{
		return 0;
	}

	public bool CheckNightTime(int time)
	{
		return false;
	}

	public bool CheckSleepingTime(int time)
	{
		return false;
	}

	internal bool CheckPointInPolygon(int x, int y, int[][] aPoint)
	{
		return false;
	}

	public int[] GetEvenlyDivisionArea(int left, int right, int padding, int index, int max)
	{
		return null;
	}

	public void BubbleSort(int[] list)
	{
	}

	public int GetIsometricX(int xi, int yi)
	{
		return 0;
	}

	public int GetIsometricY(int xi, int yi)
	{
		return 0;
	}

	public BaseData[] AdjustDataList(BaseData[] list, int id)
	{
		return null;
	}

	public void SerializeScripts(OutputStream os, Vector scripts)
	{
	}

	public Vector DeserializeScripts(InputStream stream)
	{
		return null;
	}

	public SubForm ExecEvent(int id, string args, int[] argi)
	{
		return null;
	}

	public bool CheckAlreadyEvent(int id)
	{
		return false;
	}

	public bool CheckAllEndEvent(int id)
	{
		return false;
	}

	public SubForm ExecuteScript(int[][] script, bool popup, string args, int[] argi, int line)
	{
		return null;
	}

	public SubForm ExecuteScript(int[][] script, bool popup, string args, int[] argi, int line, int talkCharaType, int talkCharaIndex)
	{
		return null;
	}

	public SubForm ExecuteScript(int[] scr, bool popup, string args, int[] argi)
	{
		return null;
	}

	public SubForm ExecuteScript(int[] scr, bool popup, string args, int[] argi, int[][] script)
	{
		return null;
	}

	public bool CheckTermScript(int[][] terms)
	{
		return false;
	}

	public bool CheckTermScript(int[] terms)
	{
		return false;
	}

	public int GetDelayId(int[][] script)
	{
		return 0;
	}

	public int[][] GetDelayScript(int delayId)
	{
		return null;
	}

	public static void Print(string str)
	{
	}

	public void ClearZSortObjects()
	{
	}

	public void InsertGameObject(int type, int id, int depth, int seb, int frame, int x, int y)
	{
	}

	public void InsertGameObject(int type, int id, int depth, int img, int seb, int frame, int x, int y)
	{
	}

	public void InsertGameObject(int type, int id, int depth, int seb, int frame, int x, int y, bool dark)
	{
	}

	public void InsertGameObject(int type, int id, int depth, int img, int seb, int frame, int x, int y, bool dark)
	{
	}

	public void InsertGameObject(int type, int id, int depth, int img, int seb, int frame, int x, int y, bool dark, int layer)
	{
	}

	public void DrawZSortObjects(Graphics g)
	{
	}

	public void DrawZSortObjects(Graphics g, bool offscreen)
	{
	}

	public void DrawZSortObjects(Graphics g, bool offscreen, int typeBits)
	{
	}

	public void AddPopupScriptBuffer(int[] script, int popId, string popMsg)
	{
	}

	public void Sb_clear()
	{
	}

	public int GetSeason()
	{
		return 0;
	}

	public void ClearPopupMessages()
	{
	}

	public void AddPopupMessage(int id, string args)
	{
	}

	public void AddPopupMessage(int id, string args, int wait)
	{
	}

	public void AddPopupMessage(int id, string msg, int wait, int time)
	{
	}

	public void AddPopuupMessageLvUp(int id, string args, int[][] param, int charaDataId)
	{
	}

	public void AddPopuupMessageGetTPoint(int id, string args, int[] param)
	{
	}

	public void AddPopuupMessageBossExist(int id, string args, int[] param)
	{
	}

	public void RemovePopupMessages(int id)
	{
	}

	public void DrawPopupMessage(Graphics g, int bottom)
	{
	}

	public void Draw_helpMessage(Graphics g, string text, int y)
	{
	}

	public void Draw_helpMessage2(Graphics g, string text, int y, int[][] param, int charaDataId)
	{
	}

	public void Draw_helpMessage_townPoint(Graphics g, string text, int y, int[] param)
	{
	}

	public void Draw_helpMessage_bossExist(Graphics g, string text, int y, int[] param)
	{
	}

	public void UpdatePopupMessage()
	{
	}

	public object[] GetPopupMessage(int key)
	{
		return null;
	}

	public bool ChExistPopup(int id)
	{
		return false;
	}

	public int GetExistPopupNum(int id)
	{
		return 0;
	}

	public void Draw_money(Graphics g, int dx, int dy, long value, int seb)
	{
	}

	public void Draw_parsent(Graphics g, int dx, int dy, long value, int seb)
	{
	}

	public void Draw_count(Graphics g, int dx, int dy, long value, int seb)
	{
	}

	public void Draw_count2(Graphics g, int dx, int dy, long value, int seb)
	{
	}

	public void Draw_count3(Graphics g, int dx, int dy, long value, int seb)
	{
	}

	public void Draw_count4(Graphics g, int dx, int dy, long value, int seb)
	{
	}

	public void Draw_div(Graphics g, int dx, int dy, long value1, long value2, int seb)
	{
	}

	public void Draw_multiValue(Graphics g, int dx, int dy, long value, int seb)
	{
	}

	public void Draw_plusValue(Graphics g, int dx, int dy, long value, int seb)
	{
	}

	public void Draw_minusValue(Graphics g, int dx, int dy, long value, int seb)
	{
	}

	public void Draw_plus(Graphics g, int dx, int dy, int num, int seb)
	{
	}

	public void Draw_plus_left(Graphics g, int dx, int dy, int num, int seb)
	{
	}

	public void Draw_star(Graphics g, int dx, int dy, int starNum, int starMax)
	{
	}

	public void Draw_medal(Graphics g, int dx, int dy, int num)
	{
	}

	public void Draw_medal2(Graphics g, int dx, int dy, int num)
	{
	}

	public void Draw_medal3(Graphics g, int dx, int dy, int num, bool isEnuough)
	{
	}

	public void Draw_fukidashi(Graphics g, string str, int dx, int dy)
	{
	}

	public static int GetFig(long value)
	{
		return 0;
	}

	public static void JumpFullVersion()
	{
	}

	public static void JumpStoreBouken2()
	{
	}

	public static void DrawBouken2Button(Graphics g, float x, float y, float scale = 0.5f)
	{
	}

	public static void DrawButtonSeb(Graphics g, ResourceManager res, int sebIndex, int sebFrame, float buttonX, float buttonY, int buttonW, int buttonH, GameView view, int buttonValue, float scale = 0.5f)
	{
	}

	public static bool IsSystemLanguage()
	{
		return false;
	}

	public bool GetIsOriginalLanguage()
	{
		return false;
	}
}
