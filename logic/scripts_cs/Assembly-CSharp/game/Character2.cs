using data;
using java.io;
using java.util;
using kairo.unity.m3d4.util3d;
using kairo.unity.ui;
using main;

namespace game;

public class Character2
{
	public static AppData apdat_;

	public static Canvas canvas_;

	public static UserData udat_;

	public int charaDataId_;

	public int uid_;

	public int objType_;

	public int objSize_;

	public int bodyImg_;

	public int animeIndex_;

	public int direct_;

	public int seb_;

	public int sebCnt_;

	public Vector script_;

	public Vector3D pos_;

	public Vector3D shadowPos_;

	public Vector3D goalPos_;

	public Vector3D goalPos2_;

	public Vector3D v_;

	public int[] address_;

	public int[] address2_;

	public int[] screen_pos_;

	public int[] old_screen_pos_;

	public bool chargeMiss_;

	public int chargeLoopNum_;

	public int chargeLoopMax_;

	public int flag_;

	public int state_;

	public int stateCnt_;

	public int stateValue_;

	public int moveState_;

	public int coliState_;

	public int coliBallState_;

	public Vector routeData_;

	public int routeIndex_;

	public int[] cntUsePlace_;

	public int lastUseTenantUID_;

	public int cntUseTenant_;

	public int cntInTownWalk_;

	public int cntOutWalk_;

	public int haveObj_;

	public int[] useTenant_;

	public int nonGravityCnt_;

	public int campCnt_;

	public Character2 rescueChara_;

	public Character2 monsterBoss_;

	public int actType_;

	public int monsterArmyDataId_;

	public int dungeonProgress_;

	public int dungeonProgressPri_;

	public int dungeonProgressEva_;

	public int dungeonChargeNum_;

	public int dungeonState_;

	public int dungeonStateCnt_;

	public int moveStopCnt_;

	public int gender_;

	public int jobId_;

	public int weaponId_;

	public int weaponIdNext_;

	public int armourIdNext_;

	public int accessoryIdNext_;

	public bool chargeRoll_;

	public int data_nockBackDamage_;

	public bool isRecoverChara_;

	private MAA maa_;

	private MAAGroup maaGroup_;

	public bool flg_tmepBoss;

	public int[] powerBar_;

	public int chargeTime_;

	public int effD_damage;

	public int effD_hitNum;

	public int effD_hitTime;

	public bool effD_miss;

	public int actNum_;

	public int cancelMoveAreaCnt_;

	public Vector3D monsterChargePos_;

	public int lastChargeFrame_;

	public int damageCnt;

	public bool isInTown_;

	public int monsterActPolicy_;

	public Character2 nearEnemy_;

	public float nearEnemyDis_;

	public bool[] isInMoveArea;

	public int loadUid_rescueChara_;

	public int loadUid_monsterBoss_;

	public int loadUid_maa_;

	public int entrance_time_;

	public int goHomeStopCnt_;

	public int goHomeStopCnt2_;

	public int goHomeStopCnt3_;

	public int isInMoveAreaFalseCnt_;

	public const int FLG_NOTDISP = 1;

	public const int FLG_ANIME = 2;

	public const int FLG_CHARGE = 4;

	public const int FLG_JOINBATTLE = 8;

	public const int FLG_CAMP = 16;

	public const int FLG_HOSPITAL = 32;

	public const int FLG_MOVESTOP = 64;

	public const int FLG_BATTLEINGROUP = 128;

	public const int FLG_USEINN_RESCUE = 256;

	public const int FLG_GOHOME = 512;

	public const int FLG_GOHOME_NOTRETURN = 1024;

	public const int FLG_AURA = 2048;

	public const int FLG_AURA_MONSTER = 4096;

	public const int FLG_FIRSTCHARA = 8192;

	public const int FLG_BOSS = 16384;

	public const int FLG_NON_MOVEAREA = 32768;

	public int[] directBox_;

	public const int DIRECTBOX_MAX = 4;

	public const int PB_ADDVALUE = 0;

	public const int PB_NOW = 1;

	public const int PB_PRI = 2;

	public const int PB_AFTER = 3;

	public const int PB_FLG = 4;

	public const int PB_CNT = 5;

	public const int PB_END = 6;

	public const int NOCKBACK_TIME = 6;

	public static float GRAVITY;

	public static float NOCKBACK_VY;

	public const int JAMPGLAD_TIME = 14;

	public static float GRAVITY_JAMPGALD;

	public static float JAMPGLAD_VY;

	public const int CANNON_DIS_Y = 120;

	public const int CANNON_TIME = 60;

	public static float CANNON_VY;

	public static float CANNON_GRAVITY;

	public const int DUNGEONOUT_DIS_Y = 40;

	public const int DUNGEONOUT_TIME = 36;

	public static float DUNGEONOUT_GRAVITY;

	public const int USET_AX = 0;

	public const int USET_AY = 1;

	public const int USET_TDATAID = 2;

	public const int USET_TUID = 3;

	public const int USET_MAX = 4;

	public static int MISS_RATE;

	public static int NOCKBACK_HPRATE_HUMAN;

	public static int NOCKBACK_HPRATE_MONSTER;

	public static int DROPITEM_RATE;

	public static readonly int[][] USETENANT_RATE;

	public static readonly int[][] USEOUTTOWN_RATE_SUB;

	public const int SEB_H_WALK = 0;

	public const int SEB_H_SLASH = 1;

	public const int SEB_H_BOW = 2;

	public const int SEB_H_SPEAR = 3;

	public const int SEB_H_MAGIC = 4;

	public const int SEB_H_ROTATTESLASH = 5;

	public const int SEB_H_JAMPGLAD = 6;

	public const int SEB_H_DOWN = 7;

	public const int SEB_H_HAVEWALK = 8;

	public const int SEB_H_BUYWEAPON = 9;

	public const int SEB_H_BUY = 10;

	public const int SEB_H_RELAX = 11;

	public const int SEB_H_END = 12;

	public const int SEB_M_WALK = 0;

	public const int SEB_M_CHARGE = 3;

	public const int SEB_M_CHARGE2 = 6;

	public const int SEB_M_DIE = 9;

	public const int SEB_M_END = 12;

	public static readonly string[] SEB_NAME;

	public static readonly string[] SEB_NAME_MONSTER;

	public static int SEB_H_WALK_ASPEED;

	public static readonly int[] SEB_H_WALK_MONSTER_SPEED;

	public static readonly int[] SEB_H_CHARGE_MONSTER_SPEED;

	public static readonly int[][] HUMAN_ANIME;

	public static readonly int[] HUMAN_ANIME_SEB;

	public static readonly int[][] HUMAN_ANIME_SEB_F;

	public static readonly int[][][] WEAPON_ANIME_F;

	public static readonly int[] MONSTER_CHARGE_ANIME;

	public static readonly int[] MONSTER_CHARGE_ANIME2;

	public static readonly int[] MONSTER_DIE_ANIME;

	public static int[][] body_off;

	public static int[][][] body_off_slash;

	public const int DRAW_HEAD_OX = 0;

	public const int DRAW_HEAD_OY = 1;

	public const int DRAW_HEAD_SEB = 2;

	public const int DRAW_HEAD_IMG = 3;

	public const int DRAW_HEAD_F = 4;

	public const int DRAW_BODY_OX = 5;

	public const int DRAW_BODY_OY = 6;

	public const int DRAW_BODY_SEB = 7;

	public const int DRAW_BODY_IMG = 8;

	public const int DRAW_BODY_F = 9;

	public const int DRAW_HAT_IMG = 10;

	public int[] draw_param;

	public const int LAYER_HEAD_FRONT = 0;

	public const int LAYER_HEAD_BACK = 1;

	public const int IMG_W = 14;

	public const int IMG_H = 20;

	public int[] camera_pos;

	public const int SCR_MOVE_GOALPOS = 0;

	public const int SCR_WAIT = 1;

	public const int SCR_CHANGE_STATE = 2;

	public const int SCR_CHANGE_SEB = 3;

	public const int SCR_CHANGE_DIRECT = 4;

	public const int SCR_FLAG = 5;

	public const int SCR_FLAG_ON = 6;

	public const int SCR_FLAG_OFF = 7;

	public const int SCR_GOTENANT = 8;

	public const int SCR_GOOUTTOWN = 9;

	public const int SCR_OUTWALK = 10;

	public const int SCR_OUTWALK_TOPLACE = 11;

	public const int SCR_OUTWALK_MONSTER = 12;

	public const int SCR_MONSTER_BOSSAROUND = 13;

	public const int SCR_HUMAN_CHARGE = 14;

	public const int SCR_HUMAN_MAGIC = 15;

	public const int SCR_HUMAN_RECOVER = 16;

	public const int SCR_MONSTER_CHARGE = 17;

	public const int SCR_CAHRAFUKIDASHI = 18;

	public const int SCR_CAHRA_EFTUSE = 19;

	public const int SCR_GETRANKUPPOINT = 20;

	public const int SCR_TENANTUSE = 21;

	public const int SCR_SETPOSY = 22;

	public const int SCR_SETPARABOLADATA = 23;

	public const int SCR_FINISHTENANTUSE = 24;

	public const int SCR_EFFECT_RECOVER = 25;

	public const int SCR_RETURN_TOWN = 26;

	public const int SCR_EFFECT_CHANGEWEAPON = 27;

	public const int SCR_CHANGE_WEAPON = 28;

	public const int SCR_EFFECT_CHANGEARMOUR = 29;

	public const int SCR_CHANGE_ARMOUR = 30;

	public const int SCR_GETNICOVALUE = 31;

	public const int SCR_JAMPGLADVY = 32;

	public const int SCR_ITEMOPEN = 33;

	public int insertScriptIndex_;

	public const int ACTID_FREERUN = 0;

	public const int ACTID_RECEIVEBALL = 1;

	public const int ACTID_CHARGE = 2;

	public const int ACTID_DRIBBLE = 3;

	public const int ACTID_GK = 4;

	public const int ACTID_STOP = 5;

	public const int ACTID_SEB = 6;

	public const int ACTID_KICKOFF_PASS = 7;

	public const int ACTID_THROWIN_PASS = 8;

	public const int ACTID_GOALKICK = 9;

	public const int ACTID_CONNERKICK = 10;

	public const int ACTID_GOAL_SCORER = 11;

	public const int ACTID_GOAL_SCORER_SUB = 12;

	public const int ACTID_GOAL_ENEMY = 13;

	public const int OBJTYPE_HUMAN = 0;

	public const int OBJTYPE_MONSTER = 1;

	public const int STATE_GOTENANT = 0;

	public const int STATE_BATTLE = 1;

	public const int STATE_HUMAN_DOWN = 2;

	public const int STATE_MONSTER_DIE = 3;

	public const int STATE_NOCKBACK = 4;

	public const int STATE_OUTWALK = 5;

	public const int STATE_MONSTER_APPEAR = 8;

	public const int STATE_MONSTER_APPEAR2 = 9;

	public const int STATE_HUMAN_WIN = 10;

	public const int STATE_HUMAN_GOITEM = 11;

	public const int STATE_HUMAN_GETITEM = 12;

	public const int STATE_HUMAN_GORESCUE = 13;

	public const int STATE_TENANTUSE = 14;

	public const int STATE_PARABOLA_AUTOMOVE = 15;

	public const int STATE_RESCUED = 16;

	public const int STATE_MONSTER_ACT = 17;

	public const int STATE_BATTLE_PREPARE = 18;

	public const int STATE_GOHOME = 19;

	public const int STATE_DUNGEONOUT = 20;

	public static readonly string[] STATE_NAME;

	public const int ACTINFO_WEAPON = 0;

	public const int ACTINFO_MAGIC = 1;

	public const int ACTINFO_STOP0 = 2;

	public const int ACTINFO_STOP = 3;

	public const int ACTINFO_STOP_MAANOTHING = 4;

	public const int ACTINFO_STOP_EVAALL0 = 5;

	public const int ACTINFO_MOVE = 6;

	public const int ACTINFO_MOVE_CANCEL_BATTLE = 7;

	public const int ACTINFO_MOVE_CANCEL_NOCKBACK = 8;

	public int actInfo_;

	public static readonly string[] ACTINFO_NAME;

	public static readonly int[] ACTINFO_COLOR;

	public const int MACTPOLICY_M_C = 0;

	public const int MACTPOLICY_MN_C = 1;

	public const int MACTPOLICY_MN_CN = 2;

	public static readonly int[] MAP_RATE;

	public static readonly int[] MAP_RATE_BOSS;

	public Vector3D old_pos;

	public float temp_dis;

	public bool dungeonFrontChara;

	public int[] effect_pos;

	public static int[] ENEMY_SIZE_NUM;

	public static Vector3D temp_gpos;

	public static int[] temp_spos;

	public static int[] temp_cpos;

	public const int DOWN_TIME = 900;

	public const int MONSTE_APPEAR_JAMPTIME = 12;

	public const int MONSTE_APPEAR_JAMPTIME_WAIT = 6;

	public const float BATTLESTART_DIS = 300f;

	public static float MOVE_SPEED;

	public const int HAVEOBJ_DOWNCHARA = -2;

	public const int HAVEOBJ_NONE = -1;

	public const int HAVEOBJ_TREASUREBOX = 0;

	public const int DAMAGE_TIME = 7;

	public const int CAMP_TIME = 150;

	public static readonly int[][] OFF_EFPINCE;

	public const int GENDER_MAN = 0;

	public const int GENDER_WOMAN = 1;

	public static float[] MONSTER_CHARGE_MOTION_PY1;

	public static float[] MONSTER_CHARGE_MOTION_PY2;

	public const int UTND_A = 0;

	public const int UTND_B = 1;

	public const int UTND_NUMDAY = 2;

	public const int UTND_STAY = 3;

	public static Vector3D[] HIT_POS;

	public static bool isEntrance;

	public static bool isGohome;

	public const int CM_FORMSTATE_BATTLE = 0;

	public const int CM_FORMSTATE_HDOWN = 1;

	public const int CM_FORMSTATE_NOCKBACK = 2;

	public const int CM_FORMSTATE_HWIN = 3;

	public const int CM_FORMSTATE_HGOITEM = 4;

	public const int CM_FORMSTATE_HGORESCUE = 5;

	public const int CM_FORMSTATE_B_PRIPARE1 = 6;

	public const int CM_FORMSTATE_B_PRIPARE2 = 7;

	public const int CM_FORMSTATE_B_PRIPARE3 = 8;

	public const int CM_FORMSTATE_B_PRIPARE4 = 9;

	public const int CM_FORMSTATE_MOVECANCEL = 10;

	public const int CM_FORMSTATE_ITEMRECOVER = 11;

	public static readonly string[] CM_FORMSTATE_STR;

	public const int MOVEDIRECTDATA_MAX = 15;

	public int[] moveDirectBox;

	private int[] direct_dis_free;

	private static int body_ox;

	private static int body_oy;

	private static int body_seb;

	private static int body_img;

	private static int body_f;

	private static int[] camera_pos_shadow;

	public static int E_LINE;

	public int notBattleStartReason;

	public static readonly string[] NOBATTLESTARTREASON_STR;

	public const int BATTLE_START_LEN = 5;

	public const int GOMODE_FREE = 0;

	public const int GOMODE_SELECTDUNGEON = 1;

	public const int GOMODE_MONSTER_APPEAR = 2;

	public const int GOMODE_ITEM_COLLECT = 3;

	public const int GOMODE_INN = 4;

	public const int GOMODE_GOHOME = 5;

	public const int GOMODE_FREE_OUT = 6;

	public const int GOMODE_MONSTER_GOTOWN = 7;

	public const int GOMODE_CANNON = 8;

	private static Vector nextTenantDataList;

	private static Vector nextTenantList;

	private static int[] numGoPlace;

	public const int USE_TENANT = 0;

	public const int USE_OUTTOWN = 1;

	public const int USE_INN = 2;

	public const int USE_FORT = 3;

	public const int USE_GIMIC = 4;

	public const int USE_RETURN = 5;

	public const int USE_MAX = 6;

	private static readonly int[][] USE_PLACEPOINT;

	private static Vector goPlaceList;

	private static int[] temp_goalAddress;

	public static Vector3D charge_gpos;

	public static int[] charge_spos;

	private static Vector vec_nearEnemy;

	private static Vector vec_nearHaveObj;

	private static Vector vec_nearMAA;

	private const float DAMAGE_RATE_MIN = 0.6f;

	private const float DAMAGE_RATE_MAX = 1.3f;

	private const int DAMAGE_RATEMULT_MIN = 30;

	private const int DAMAGE_RATEMULT_MAX = 120;

	private static readonly int[] D_RATE_M;

	private const float M_DAMAGE_FIRE1 = 0.5f;

	private const float M_DAMAGE_ICE1 = 0.7f;

	private const float M_DAMAGE_LIGHT1 = 0.9f;

	private const float M_DAMAGE_FIRE2 = 1.1f;

	private const float M_DAMAGE_ICE2 = 1.3f;

	private const float M_DAMAGE_LIGHT2 = 1.5f;

	private static readonly float[][] M_DAMAGE;

	private const int E_HP = 0;

	private const int E_TIMEAFTERCHARGE = 1;

	private const int E_POSITIONNING = 2;

	private const int E_DIS_NEAR = 3;

	private const int E_DIS_FAR = 4;

	private const int E_WEAPON = 5;

	private const int E_MAGIC = 6;

	private const int E_RECOVER = 7;

	private const int E_MAX = 8;

	private static int[][] E_DACT;

	private static int[] E_DACT_EVA;

	private static int E_EVA_INDEX;

	private static int E_EVA_MAX;

	public static readonly string[] E_NAME;

	private static int ESUB_POSSUM;

	private static int ESUB_DIS;

	private static int ESUB_MAX;

	private static int[][] E_DAACT_SUB;

	public static readonly float[][] ACT_WEIGHTS;

	public static float[] ACT_WEIGHTS_SUM;

	private const float AMM1 = 1f;

	private const float AMM2 = 0.8f;

	private const float AMM3 = 0.7f;

	public static readonly float[] ACT_MULTI_MOVE;

	public static readonly float[][] ACT_WEIGHTS2;

	public static readonly int[][][] ACT_RATE;

	public static readonly int[][][] ACT_RATE2;

	public const int ACTTYPE_ACCESS = 0;

	public const int ACTTYPE_MAGIC = 1;

	public const int ACTTYPE_WEAPON = 2;

	public static readonly int[][] ACT_TYPE;

	public static int DEBUGLOG_CNT;

	public static int DEBUG_1KEYSTOP_MODE;

	public const int WEAPOINANIME_WALK = 0;

	public const int WEAPOINANIME_SLASH = 1;

	public const int WEAPOINANIME_BOW = 2;

	public const int WEAPOINANIME_SPEAR = 3;

	public const int WEAPOINANIME_MAGIC = 4;

	private static int[] cma_address2;

	private static int CH_LINE;

	private static readonly string[] CH_LINE_STR;

	private const float NOCKBACK_SPEED = 20f;

	private const float GROUND_FRICTION = 0.6f;

	public const int ACTAFTERARRIVE_PARAM_NORMAL = 0;

	public const int ACTAFTERARRIVE_PARAM_HDOWN = 1;

	public const int ACTAFTERARRIVE_PARAM_RESCUE = 2;

	private Vector walkAreaList;

	private Vector3D walkAreaPos;

	public const int WALKMODE_NORMAL = 0;

	public const int WALKMODE_ENEMYAREA = 1;

	private static Vector appearMonsterList;

	public const int FID_SELECTDUNGEON = 0;

	public const int FID_CAMP = 1;

	public static readonly string[] FUKIDASHI_STR;

	public static int[] FUKIDASHI_W;

	private static int[] df_cpos;

	public const int EFF_DAMAGE = 0;

	public const int EFF_DAMAGE2 = 1;

	public const int EFF_DAMAGE3 = 2;

	public const int EFF_GETMONEY = 3;

	public const int EFF_MAGICSTART = 4;

	public const int EFF_EXPLOSION = 5;

	public const int EFF_RECOVER1 = 6;

	public const int EFF_RECOVER2 = 7;

	public const int EFF_SATSMOKE = 8;

	public const int EFF_SATSMOKE_DEST = 9;

	public const int EFF_CHARGE = 10;

	public const int EFF_FUKIDASHI = 11;

	public const int EFF_CHARAFUKIDASHI = 12;

	public const int EFF_CHARA_EFTUSE = 13;

	public const int EFF_LVUP = 14;

	public const int EFF_CHANGEWEAPON = 15;

	public const int EFF_MAGIC = 16;

	public const int EFF_SATSMOKE01 = 17;

	public const int EFF_SATSMOKE02 = 18;

	public const int EFF_SATSMOKE03 = 19;

	public const int EFF_MISS = 20;

	public const int EFF_GET_ARMOUR = 21;

	public const int EFF_GET_ACCESSORY = 22;

	public const int EFF_CHARGEWIND = 23;

	public const int EFF_TRA_GETEXP = 24;

	public const int EFF_NICONICO = 25;

	public const int EFF_PUTUP = 26;

	public const int EFF_MAX = 27;

	public static readonly string[] EFF_NAME;

	public Vector effect_;

	public Vector effectMagicAddList_;

	public static int[][][] EFPOS_DATA;

	public static readonly int[] EFF_DAMAGE_DIS_Y;

	public static readonly int[] EFF_DAMAGE_TIME;

	public static readonly int[] EFF_DAMAGE2_DIS_Y;

	public static readonly int[] EFF_DAMAGE2_TIME;

	public static readonly int[] EFF_GETMONEY_DIS_Y;

	public static readonly int[] EFF_GETMONEY_TIME;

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

	public const int EFF_FUKIDASHI_TIME = 30;

	public const int EFF_CHARGE_TIME = 5;

	public const int EFF_LVUP_TIME = 48;

	public static readonly int[] EFF_CHANGEWEAPON_DIS_Y;

	public static readonly int[] EFF_CHANGEWEAPON_TIME;

	public static readonly int[] EFF_SATSMOKE01_TIME;

	public static readonly int[] EFF_SATSMOKE02_TIME;

	public static readonly int[] EFF_SATSMOKE03_TIME;

	public static readonly int[] EFF_SATSMOKE01_DIS_Y;

	public static readonly int[] EFF_SATSMOKE02_DIS_Y;

	public static readonly int[] EFF_SATSMOKE03_DIS_Y;

	public static readonly int[] EFF_MISS_TIME;

	public static readonly int[] EFF_MISS_DIS_Y;

	public static readonly int[][] EFF_CHANGEWEAPON_OFF;

	public static readonly int[] EFF_GETARMOUR_DIS_Y;

	public static readonly int[] EFF_GETARMOUR_TIME;

	public static readonly int[] EFF_CHARGEWIND_TIME;

	public static readonly int[] EFF_EXPUP_DY;

	public static readonly int[] EFF_NICONICO_DY;

	public static readonly int[] EFF_NICONICO_TIME;

	public static readonly int[] EFF_PUTUP_TIME;

	public static readonly int[] EFF_PUTUP_DY;

	public const int EFF_CHARA_EFTUSE_DY = -20;

	public const int EFF_CHARA_EFTUSE_TIIME = 40;

	public const int MAGICID_START = 0;

	public const int MAGICID_EXPLOSION = 1;

	public const int MAGICID_RECOVER1 = 2;

	public const int MAGICID_RECOVER2 = 3;

	public const int MAGICID_FIRE = 4;

	public const int MAGICID_ICE = 5;

	public const int MAGICID_LIGHTING = 6;

	public const int MAGICID_FIRE3 = 7;

	public const int MAGICID_ICE3 = 8;

	public const int MAGICID_LIGHTING3 = 9;

	public const int MAGIC_ATTRIBUTE_FIRE = 0;

	public const int MAGIC_ATTRIBUTE_ICE = 1;

	public const int MAGIC_ATTRIBUTE_LIGHTING = 2;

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

	private int[] ef_cpos;

	public const int CF_ID_YARARE = 0;

	public const int CF_ID_CHARGE = 1;

	public const int CF_ID_DOWN = 2;

	public const int CF_ID_DOWING = 3;

	public const int CF_ID_DOWN_RETURN = 4;

	public const int CF_ID_BATTLE_WIN = 5;

	public const int CF_ID_BATTLESTART_A = 6;

	public const int CF_ID_BATTLESTART_B = 7;

	public const int CF_ID_SEARCH = 8;

	public const int CF_ID_TENANT_USE = 9;

	public const int CF_ID_TOWN_GOOUT = 10;

	public const int CF_ID_TOWN_RETURN = 11;

	public const int CF_ID_GET_ITEM = 12;

	public const int CF_ID_GET_RESCUE = 13;

	public const int CF_ID_GET_TREASUREBOX = 14;

	public const int CF_ID_USE_FORT = 15;

	public const int CF_ID_USE_CANNON = 16;

	public const int CF_ID_RESCUE = 17;

	public const int CF_ID_NOTRETURN = 18;

	public static readonly int[] CF_RATE;

	public const int CF_TIME_NORMAL = 30;

	public static readonly int[] CF_TIME;

	public static readonly string[] CF_STR2;

	public static readonly string[][] CF_STR;

	public static readonly int[][] CF_STR_PARAM_SEB;

	public static int FUKIDASHI_END;

	public static readonly int[][] CF_STR_PARAM_SEB_EN;

	public static int[][] CF_STR_PARAM_LEN;

	private static Vector3D adjustPos;

	public static readonly int[] PB_ANIME_TIME_DAMAGE;

	public static readonly int[] PB_ANIME_TIME_RECOVER;

	public const int POWERBAR_W = 20;

	public const int POWERBAR_W_INN = 28;

	public const int POWERBAR_H = 4;

	private static int[] nineBlock_eva;

	private static int[] nineBlock_posEva;

	private static int[] nineBlock_disEva;

	private static float[] nineBlock_dis;

	private static Vector3D nineBlock_tempPos;

	private static float w_dis;

	private static float w_position;

	private static Vector appearAreaList;

	public void Init(int objType, int objIndex, int charaDataId)
	{
	}

	public void Clear()
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public void Deserialize2()
	{
	}

	public void SetMoveDirectBox(int direct8)
	{
	}

	public bool ChMoveDirect(int ch_direct, int act_id)
	{
		return false;
	}

	public void Move(Vector3D go_pos, int act_id, int speed_eva, bool isTrainingMove)
	{
	}

	public bool Script()
	{
		return false;
	}

	public int[] GetFirstScript()
	{
		return null;
	}

	public void ClearScript()
	{
	}

	public void AddCommandMoveGoalPos(int goalPos_x, int goalPos_z)
	{
	}

	public void AddCommandWait(int wait, bool flg_disp)
	{
	}

	public void AddCommandWait(int wait)
	{
	}

	public void AddCommandWaitStop(int wait)
	{
	}

	public void AddCommandChangeState(int state)
	{
	}

	public void AddCommandChangeSeb(int seb)
	{
	}

	public void AddCommandChangeDirect(int direct)
	{
	}

	public void AddCommandFlag(int flag)
	{
	}

	public void AddCommandFlagOn(int bits)
	{
	}

	public void AddCommandFlagOff(int bits)
	{
	}

	public void AddCommandGoTenant(int mode)
	{
	}

	public void AddCommandGoOutTown()
	{
	}

	public void AddCommandOutWalk(int walkMode)
	{
	}

	public void AddCommandOutWalk_toPlace()
	{
	}

	public void AddCommandOutWalkMonster()
	{
	}

	public void AddCommandMonsterBossAround()
	{
	}

	public void AddCommandHumanCharge()
	{
	}

	public void AddCommandMonsterCharge()
	{
	}

	public void AddCommandHumanMagic()
	{
	}

	public void AddCommandHumanRecover()
	{
	}

	public void AddCommandCharaFukidashi(int charaFukidashiId)
	{
	}

	public void AddCommandCharaFukidashi(int charaFukidashiId, int wait)
	{
	}

	public void AddCommandEfTenantUse(int wait, int efTenantUseType, int efTenantUseValue)
	{
	}

	public void AddCommandGetRankUpPoint(int rankUpActId)
	{
	}

	public void AddCommandTenantUse()
	{
	}

	public void AddCommandSetPosY(int posy, int cnt)
	{
	}

	public void AddCommandSetParabolaData()
	{
	}

	public void AddCommandFinishTenantUse()
	{
	}

	public void AddCommandRecoverEffect(int recover)
	{
	}

	public void AddCommandReturnTown()
	{
	}

	public void AddCommandChangeWeaponEffect(int now_weaponId, int next_weaponId)
	{
	}

	public void AddCommandChangeWeapon(int nextWeaponId)
	{
	}

	public void AddCommandChangeArmourEffect(int effId, int next_armourId)
	{
	}

	public void AddCommandChangeArmour(int slot, int next_armourId)
	{
	}

	public void AddCommandGetNicoValue(int frame)
	{
	}

	public void AddCommandSetJAMPGLADVY()
	{
	}

	public void AddCommandItemOpenSe()
	{
	}

	public void AddCommand(int[] script)
	{
	}

	public void ChangeState(int next_state)
	{
	}

	public void ChangeMoveState(int from)
	{
	}

	public void ChangeSeb(int seb)
	{
	}

	public int SetDrawParam()
	{
		return 0;
	}

	public int SetDrawParam(int body_id, int seb, int animeIndex, int updateCnt)
	{
		return 0;
	}

	public void Draw_human(Graphics g, int x, int y, int layer_id, bool isSoccerForm)
	{
	}

	public void Draw_monster(Graphics g, int x, int y, int layer_id, bool isSoccerForm)
	{
	}

	public void Draw(Graphics g, int index)
	{
	}

	public bool UserMonsterSpPos()
	{
		return false;
	}

	public static void Draw_weapon(Graphics g, int dx, int dy, int direct, int seb, int weaponId, int animeIndex, int weaponAnimeIndex, bool zsort)
	{
	}

	public bool Control()
	{
		return false;
	}

	public bool ChBattlePrepareStart()
	{
		return false;
	}

	public bool ChBattleStart()
	{
		return false;
	}

	public bool IsInFightArea2(Character2 enemy, int[] charger_address2)
	{
		return false;
	}

	public static bool IsBattleChara(Character2 chara)
	{
		return false;
	}

	public bool IsInChargeLength(Character2 enemy, Vector3D chargerPos, float chargeLength)
	{
		return false;
	}

	public bool ChBattleEnd()
	{
		return false;
	}

	public bool Update()
	{
		return false;
	}

	public bool SetGoTenant(int goMode)
	{
		return false;
	}

	public Mapchip DecideNextPoint(Vector nextPointList, int goMode)
	{
		return null;
	}

	public Mapchip GetMapchip(int goMode, int role, int numElement, Vector mapchipList)
	{
		return null;
	}

	public Mapchip GetMapchip2(int goMode, Vector nextPointList)
	{
		return null;
	}

	public int GetGoRatePoint(int useId)
	{
		return 0;
	}

	public void SetRouteEndCompact(int speed_id)
	{
	}

	public void SetCharaUseTenantData(Mapchip goal)
	{
	}

	public void Proc_spOnMapchip()
	{
	}

	public void Proc_spOnMapchip2()
	{
	}

	public bool Proc_move(int address_x, int address_y)
	{
		return false;
	}

	public bool Proc_move(Vector3D goalPos)
	{
		return false;
	}

	public bool Proc_humanCharge()
	{
		return false;
	}

	public bool Proc_humanMagic()
	{
		return false;
	}

	public bool Proc_humanRecover()
	{
		return false;
	}

	public bool Proc_monsterCharge()
	{
		return false;
	}

	public bool IsInChargeJudge()
	{
		return false;
	}

	public bool IsInSebEnd()
	{
		return false;
	}

	public void SetMonsterMotionParam()
	{
	}

	public bool IsCharging()
	{
		return false;
	}

	public void SetCharge(Character2 enemy)
	{
	}

	public void SetMagic(Character2 enemy)
	{
	}

	public void SetRecover(Character2 enemy)
	{
	}

	public Character2 GetNearEnemy2()
	{
		return null;
	}

	public ItemObj GetNearItem()
	{
		return null;
	}

	public Character2 GetNearDownChara()
	{
		return null;
	}

	public MAA GetNearMAA()
	{
		return null;
	}

	public static int GetAddressDis(int[] address1, int[] address2)
	{
		return 0;
	}

	public static int GetAddressDis(int address1_x, int address1_y, int address2_x, int address2_y)
	{
		return 0;
	}

	public float GetDis(Character2 c1, Character2 c2)
	{
		return 0f;
	}

	public static int[] GetWeponOffset(int seb, int weaponType, int direct, int animeIndex)
	{
		return null;
	}

	public static int GetDamage(Character2 charger, Character2 target)
	{
		return 0;
	}

	public int GetMagicDamage(int magicIndex, Character2 charger)
	{
		return 0;
	}

	public int GetMagicIndex()
	{
		return 0;
	}

	public int GetRecover(Character2 chara)
	{
		return 0;
	}

	public static bool AddDamage(Character2 charger, Character2 target, int damage)
	{
		return false;
	}

	public static int AddRecover(int recoverValue, Character2 target)
	{
		return 0;
	}

	public static void AddRecoverDown(Character2 target, int recover)
	{
	}

	public int GetDirect(Character2 from, Character2 to)
	{
		return 0;
	}

	public int GetDirect(int[] spos1, int[] spos2)
	{
		return 0;
	}

	public void SetJobAndWeapon(int jobIndex, int weaponIndex)
	{
	}

	public void SetHp(int hp)
	{
	}

	public int GetHp()
	{
		return 0;
	}

	public void DecideCharge()
	{
	}

	public void DecideMove()
	{
	}

	public Character2 GetRecoverChara()
	{
		return null;
	}

	public void DebugLogOut()
	{
	}

	public void DebugLogOut(bool forcsStop)
	{
	}

	public static int GetAnimeIndex(int anime, int frame)
	{
		return 0;
	}

	public static int GetWeaponAnimeIndex(int seb)
	{
		return 0;
	}

	public void SetFirstParam()
	{
	}

	public bool ChIsInMoveArea()
	{
		return false;
	}

	public void NockBack(Character2 charger)
	{
	}

	public int GetHpMax()
	{
		return 0;
	}

	public static int GetDieRateValue(MonsterData monsterData, int value, int root)
	{
		return 0;
	}

	public static int GetDieRateBossValue(MonsterData monsterData, int value, int root)
	{
		return 0;
	}

	public int GetUseTenantRate()
	{
		return 0;
	}

	public static int GetHumanUniqueId()
	{
		return 0;
	}

	public static int GetMonsterUniqueId()
	{
		return 0;
	}

	public void Arrive(Tenant tenant, TenantData tenantData)
	{
	}

	public bool ActAfterArrive(TenantData tenantData)
	{
		return false;
	}

	public bool ActAfterArrive(TenantData tenantData, int methodParam)
	{
		return false;
	}

	public bool ActAfterArriveMonster(TenantData tenantData)
	{
		return false;
	}

	public int DownHaveObj(Tenant tenant, TenantData tenantData)
	{
		return 0;
	}

	public bool IsUserOutTown()
	{
		return false;
	}

	public void SetOutWalk(int walkMode)
	{
	}

	public void SetOutWalk_toPlace()
	{
	}

	public void SetOutWalkMonster()
	{
	}

	public void SetMoveBossAround()
	{
	}

	public bool IsInTown()
	{
		return false;
	}

	public static int GetAppearMonsterDataId()
	{
		return 0;
	}

	public static int GetAppearMonsterDataId_Quest(QuestData questData, bool boss)
	{
		return 0;
	}

	public static bool GatherGoDungeon(Vector joinList)
	{
		return false;
	}

	public void Update_appearMonster()
	{
	}

	public bool IsHaveObject()
	{
		return false;
	}

	public static void Draw_fukidasi_cpos(Graphics g, int fukidashiId, int dx, int dy)
	{
	}

	public void AddEffectDamage(int sx, int sy, int value, int state)
	{
	}

	public void AddEffectDamage(int sx, int sy, int value, int state, int wait)
	{
	}

	public void AddEffectDamage2(int sx, int sy, int value, int state, int ay)
	{
	}

	public void AddEffectDamage2(int sx, int sy, int value, int state, int wait, int ay)
	{
	}

	public void AddEffectDamage3(int wait, int value, int state)
	{
	}

	public void AddEffectMagicStart(int sx, int sy)
	{
	}

	public void AddEffectMoneyUp(int sx, int sy, int value, int wait)
	{
	}

	public void AddEffectExplosion(int sx, int sy)
	{
	}

	public void AddEffectRecover1(int wait, int sx, int sy)
	{
	}

	public void AddEffectRecover2(int wait, int add_cx, int add_cy)
	{
	}

	public void AddEffectRecover1(int sx, int sy)
	{
	}

	public void AddEffectRecover2(int sx, int sy)
	{
	}

	public void AddEffectSatSmoke(int sx, int sy)
	{
	}

	public void AddEffectSatSmoke2()
	{
	}

	public void AddEffectCharge(int sx, int sy, int human)
	{
	}

	public void AddEffectFukidashi(int fukidashiId)
	{
	}

	public void AddEffectCharaFukidashi(int wait, int fukidashiTime, int charaFukidashiId, int charaFukidashiIndex)
	{
	}

	public void AddEffectCharaEfTenantUse(int wait, int efTenantUseType, int efTenantUseValue)
	{
	}

	public void AddEffectLvUp(int wait)
	{
	}

	public void AddEffectChangeWeapon(int pri_weaponId, int next_weaponId)
	{
	}

	public void AddEffectgetArmour(int eff_id, int dataId)
	{
	}

	public void AddEffectMagic(int efMagicIndex, int wait, int sx, int sy)
	{
	}

	public void AddEffectSatSmoke(int effId, int wait, int sx, int sy)
	{
	}

	public void AddEffectMiss(int wait, int sx, int sy)
	{
	}

	public void AddEffectNormal(int effectId, int wait, int sx, int sy)
	{
	}

	public void AddEffectExpUp(int wait, int value)
	{
	}

	public void AddEffectNicoNico(int wait, int frame)
	{
	}

	public void AddEffectPutUp(int wait)
	{
	}

	public void DrawEffect(Graphics g, int dx, int dy)
	{
	}

	public void UpdateEffect()
	{
	}

	public void RemoveAllEffect()
	{
	}

	public void RemoveEffect(int effId)
	{
	}

	public void Regist_charaFukidashi(int charaFukidashiId)
	{
	}

	public void Regist_charaFukidashi(int charaFukidashiId, int wait)
	{
	}

	public static void Draw_charaFukidasi_cpos(Graphics g, int dx, int dy, int fukidashiId, int fukidashiIndex)
	{
	}

	public static void Draw_charaFukidasi_cpos(Graphics g, int dx, int dy, int fukidashiId)
	{
	}

	public static void Draw_charaEfTUse(Graphics g, int dx, int dy, int efType, int efValue)
	{
	}

	public CharacterData GetCharacterData()
	{
		return null;
	}

	public MonsterData GetMonsterData()
	{
		return null;
	}

	public JobData GetJobData()
	{
		return null;
	}

	public WeaponData GetWeaponData()
	{
		return null;
	}

	public void UpdateSearchItem()
	{
	}

	public void UpdateSearchRescue()
	{
	}

	public void ResetRouteData()
	{
	}

	public bool IsPurposeTenant(int address_x, int address_y)
	{
		return false;
	}

	public Tenant GetUsingTenant()
	{
		return null;
	}

	public void GoHome()
	{
	}

	public int GetHaveObj()
	{
		return 0;
	}

	public void SetHaveObj(int haveObjId)
	{
	}

	public void Proc_finishTenantUse()
	{
	}

	public bool Proc_monsterAct()
	{
		return false;
	}

	public bool Proc_moveRoute()
	{
		return false;
	}

	public void SetMagicEffect(int efMagicIndex, int sx, int sy)
	{
	}

	public static int GetMagicAttribute(int magicIndex)
	{
		return 0;
	}

	public void DownHaveObj()
	{
	}

	public bool ArriveEntrance(int[] address)
	{
		return false;
	}

	public void StartPowerBar(int addValue)
	{
	}

	public void Update_powerBar()
	{
	}

	public void Draw_powerBar(Graphics g, int dx, int dy)
	{
	}

	public static int GetHaveObjOffset(int frame)
	{
		return 0;
	}

	public void Proc_battleAct()
	{
	}

	public void Draw_stateInfo(Graphics g, int dx, int dy)
	{
	}

	public void Draw_actInfo(Graphics g, int dx, int dy)
	{
	}

	public void SetMove(Vector3D enemy_pos)
	{
	}

	public void SetMove_bossMonster(Vector3D enemy_pos)
	{
	}

	public void SetMAAGroup(MAAGroup maaGroup)
	{
	}

	public MAAGroup GetMAAGroup()
	{
		return null;
	}

	public void SetMAA(MAA maa)
	{
	}

	public MAA GetMAA()
	{
		return null;
	}

	public void RegistEffDamage(int addDamage)
	{
	}

	public void RegistEffMiss()
	{
	}

	public void UpdateEffDamage()
	{
	}

	public void DrawEffDamage(Graphics g, int dx, int dy, int mode)
	{
	}

	public void AddActNum()
	{
	}

	public void ResetActNum()
	{
	}

	public void SetDungeonOutParabolaParam(int[] appear_address)
	{
	}
}
