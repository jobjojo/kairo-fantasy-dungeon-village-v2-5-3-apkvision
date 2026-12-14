using data;
using form;
using java.io;
using java.util;
using kairo.unity.m3d4.util3d;
using kairo.unity.ui;
using main;

namespace game;

public class UserData
{
	public static AppData apdat_;

	public Canvas canvas_;

	private FormManager formMan_;

	private static UserData instance;

	public int townPoint_;

	public int townPopuarPoint_;

	public int townPopuarPointStock_;

	public int townPopuarMaxRecord_;

	public Vector tenantList_;

	public Quest selectQuest_;

	public int monsterRank_;

	public int medalNum_;

	public int nowRank_;

	public int dungeon_lastAppear_;

	public Vector joinQuestList_;

	public int[] mpotParam_;

	public static int townAddressIndex;

	public int cnt_dungeonBar_;

	public int asEventNumSeason_;

	public int monthWindowState_;

	public int monthWindowStateCnt_;

	public int monthCnt_;

	public int eventActFlg_;

	public int questNum_;

	public int questDungeonCnt_;

	public int questRank_;

	public int questActWeekNum_;

	public int[][][] records_;

	public int monthSellTop;

	public int appear_rate;

	public int[][] tpplay_stock;

	public int downNum_;

	public int itemDiscoverNum_;

	public int asEventNum_;

	public int questPoint_;

	public int residentWeekCnt_;

	public Vector addTPPList_;

	public int[][][] tpClear_;

	public int[] monthDispData_;

	public int[] monthDispDataHigh_;

	public bool[] monthDispDataHighFlg_;

	public Vector monthDieDatas;

	public int[] monthDieDatasDisp;

	public int loadData_selectQuest_;

	public int[] loadData_joinQuestList_;

	public bool townPopularBarLock_;

	public bool isExistInn_;

	public const int EVA_MAX = 1000;

	public const int TOWNPOPULARPOINT_MAX = 100;

	public const int TOWNPOINT_MAX = 999;

	public const int QUESTRANK_MAX = 5;

	public const int QUESTACTWEEK_CONTINUE = 12;

	public const int ITEMEXPLAIN_NUM = 10;

	public static readonly int[] BOSS_CLEAR_MONEY;

	public static readonly int[] BOSS_CLEAR_TPOINT;

	public int frame_;

	public static Character2 dispHuman_;

	public static Character2 dispMonster_;

	public static int HUMAN_MAX;

	public static int MONSTER_MAX;

	public static int HUMAN_MAX2;

	public static Vector3D temp_gpos;

	public static int[] temp_cpos;

	public static int flg_procDamage;

	public static int flg_procHumanNockBack;

	public static int flg_procMonsterNockBack;

	public static int efDamagePatern;

	public const float COLLISION_H = 4f;

	public const float COLLISION_H_BATTLE = 30f;

	public const float COLLISION_M = 4f;

	public const float COLLISION_MONSTER_S = 30f;

	public const float COLLISION_MONSTER_M = 30f;

	public const float COLLISION_MONSTER_L = 30f;

	public const float COLLISION_MONSTER_LL = 40f;

	public const float COLLISION_WEAPON00 = 60f;

	public const float COLLISION_W_ARROW_W = 30f;

	public const float COLLISION_W_ARROW_H = 20f;

	public const float COLLISION_W_MAGIC = 240f;

	public static readonly float[][] COLLISION_DATA;

	public static Vector3D[][] COLLISION_GPOS;

	public static int[][][] COLLISION_SPOS;

	public static int[][][][] COLLISION_WEAPON_SPOS;

	public const int COLLISIONID_PLAYER = 0;

	public const int COLLISIONID_PLAYER_BATTLE = 1;

	public const int COLLISIONID_MOVEPOINT = 2;

	public const int COLLISIONID_MONSTER_S = 3;

	public const int COLLISIONID_MONSTER_M = 4;

	public const int COLLISIONID_MONSTER_L = 5;

	public const int COLLISIONID_MONSTER_LL = 6;

	public const int COLLISIONID_WEAPON00 = 7;

	public const int COLLISIONID_W_ARROW = 8;

	public const int COLLISIONID_W_MAGIC = 9;

	public static readonly int[][] PRESENT_MENTAL_UP;

	public static readonly int[] TPP_ADDPOINT;

	public static readonly int[] TPP_ADDPOINT_PLANT;

	public const int CHARADOWN_POINT = -3;

	public const int MPOTP_KNOWLEDGE = 0;

	public const int MPOTP_MATERIAL = 1;

	public const int MPOTP_LOSTMATERIAL = 2;

	public const int MPOTP_M1 = 3;

	public const int MPOTP_M2 = 4;

	public const int MPOTP_M3 = 5;

	public const int MPOTP_M4 = 6;

	public const int MPOTP_M1_ADD = 7;

	public const int MPOTP_M2_ADD = 8;

	public const int MPOTP_M3_ADD = 9;

	public const int MPOTP_M4_ADD = 10;

	public const int MPOTP_POTLV = 11;

	public const int MPOTP_LASTSEE = 12;

	public const int MPOTP_MAX = 13;

	public const int MPOTP_ELEMENTNUM = 4;

	public static readonly int[] MPOTP_CAPACITY;

	public const int MPOTLV_MAX = 3;

	public static readonly string[] MPOTP_ELEMENTNAME;

	public const int MYHOMETAX = 30;

	public static int FLG_CONTROL_DISPPANEL;

	public static int TEST_VALUE1;

	public static int TEST_VALUE2;

	public static int TEST_VALUE3;

	public static int rankup_ok;

	public static readonly int[] QUEST_NUM;

	public const int ASEVENT_SEASON_NUM = 3;

	public const int EVENTFLG_MPOT = 1;

	public const int EVENTFLG_MPOT_NEW = 2;

	public const int EVENTFLG_QUEST = 4;

	public const int EVENTFLG_RANKUP = 8;

	public const int EVENTFLG_SHOP = 16;

	public const int EVENTFLG_TENANTMOVE = 32;

	public const int EVENTFLG_INITBUILD_ROAD = 64;

	public const int EVENTFLG_INITBUILD_TENANT = 128;

	public const int TPPLAY_ID_TOWNRANK = 0;

	public const int TPPLAY_ID_POPULAR = 1;

	public const int TPPLAY_ID_CHARANUM = 2;

	public const int TPPLAY_ID_TENANTNUM = 3;

	public const int TPPLAY_ID_QUESTNUM = 4;

	public const int TPPLAY_ID_DOWNNUM = 5;

	public const int TPPLAY_ID_MPOTNUM = 6;

	public const int TPPLAY_ID_INCOME_TENANT = 7;

	public const int TPPLAY_ID_INCOME_MONSTER = 8;

	public const int TPPLAY_ID_INCOME_CHARA = 9;

	public const int TPPLAY_ID_END = 10;

	public const int TPPLAY_STOCK_NUM = 30;

	public const int TPCLEAR_TRANK = 0;

	public const int TPCLEAR_QRANK = 1;

	public const int TPCLEAR_MAX = 2;

	public const int QUESTP_DUNGEON = 50;

	public const int QUESTP_MONSTER = 100;

	public const int QUEST_BOSS = 500;

	public static readonly string[] QUESTJOIN_FUKIDASHI;

	public static int DEBUG_DISPFPS;

	private int[] APPEAR_RATE;

	private int[] APPEAR_RATE2;

	private int[] APPEAR_RATE3;

	private static Vector getAppearChara_vec;

	private static Vector getAppearChara_vec2;

	private int dispHumanDirect;

	private static Vector3D work_scp;

	private int[][] temp_collisionData;

	public const int PUPID_LVUP = 0;

	public const int PUPID_GET_TOWNPOINT = 1;

	public const int PUPID_GET_ITEM = 2;

	public const int PUPID_KEEPCOST = 3;

	public const int PUPID_GET_MYHOME = 4;

	public const int PUPID_CHARA = 5;

	public const int PUPID_ASEVENT = 6;

	public const int PUPID_ADVERTISE = 7;

	public const int PUPID_TENANT = 8;

	public const int PUPID_GET_NICONICO = 9;

	public const int PUPID_GET_WEAPON = 10;

	public const int PUPID_GET_ARMOUR = 11;

	public const int PUPID_GET_ACCESSRY = 12;

	public const int PUPID_QUEST_DUNGEON = 13;

	public const int PUPID_QUEST_MONSTER = 14;

	public const int PUPID_QUEST_START = 15;

	public const int PUPID_SHOP_STOCK = 16;

	public const int PUPID_SHOP_NEW = 17;

	public const int PUPID_SHOP_TENANT = 18;

	public const int PUPID_BUILD_RESIDENT = 19;

	public const int PUPID_RESIDENT_UP = 20;

	public const int PUPID_GET_MEDAL = 21;

	public const int PUPID_TOWNPOPULAR = 22;

	public const int PUPID_ADD_SHOP = 23;

	public const int PUPID_QUEST_MONSTER_START = 24;

	public const int PUPID_QUEST_CONTINUE = 25;

	public const int PUPID_QUEST_CONTINUE_NOT = 26;

	public const int PUPID_QUEST_REST_1MONTH = 27;

	public const int PUPID_TAXINCOME = 28;

	public const int PUPID_BOSS_APPEAR1 = 29;

	public const int PUPID_BOSS_APPEAR2 = 30;

	public const int PUPID_BOSS_APPEAR3 = 31;

	public const int PUPID_BOSS_EXIST = 32;

	public const int PUPID_GET_JOB = 33;

	public const int PUPID_GET_MONEY = 34;

	public static readonly string[] PUP_STR;

	public static readonly int[] PUP_WAIT;

	private static Vector3D charge_gpos;

	private static int[] charge_spos;

	public const int MWSTATE_NOTDISP = 0;

	public const int MWSTATE_MONSTER = 1;

	public const int MWSTATE_INCOME = 2;

	public const int MWSTATE_NEXTSEASON = 3;

	public static readonly int[] MWANIME_MONSTER;

	public static readonly int[] MWANIME_INCOME;

	public static readonly int[] MWANIME_NEXTSEASON;

	public static readonly int[] MWANIME_ALL;

	public const int MDISP_MNUM = 0;

	public const int MDISP_MPOINT = 1;

	public const int MDISP_ADD = 2;

	public const int MDISP_SUB = 3;

	public const int MDISP_SUM = 4;

	public const int MDISP_CHARADATAID = 5;

	public const int MDISP_END = 6;

	public const int RECORD_ID_TENANT = 0;

	public const int RECORD_ID_MONSTER = 1;

	public const int RECORD_ID_CHARA = 2;

	public const int RECORD_ID_SHOP = 3;

	public const int RECORD_ID_ELSE = 4;

	public const int RECORD_ID_END = 5;

	public static readonly string[] RECORD_NAME;

	public static readonly int[] RECORD_MONTH_ID;

	public const int TPP_CNT = 0;

	public const int TPP_ADD = 1;

	public const int TPP_EFF = 2;

	public const int TPP_MAX = 3;

	public const int TPPID_CHARA = 0;

	public const int TPPID_TENANT_BUILD = 1;

	public const int TPPID_TENANT_DESTRUCT = 2;

	public const int TPPID_BOSSQUEST = 3;

	public const int TPPID_ASE_NICONICO = 4;

	public const int TPPID_ASE_POPULAR = 5;

	public const int TPPID_TSTREN_BONUS = 6;

	public const int TPPID_CHARA_DOWN = 7;

	public const int TPPID_EVENT_STOCK = 8;

	public const int TPPID_EVENT = 9;

	public static readonly int[] TPP_WAIT;

	public const int OBJMODE_TREASURE = 0;

	public const int OBJMODE_MONSTER = 1;

	public const int OBJSTATE_NORMAL = 0;

	public const int OBJSTATE_FADEOUT = 1;

	public const int OBJSTATE_ITEM_OPEN1 = 2;

	public const int OBJSTATE_ITEM_OPEN2 = 3;

	public const int OBJSTATE_BACKJAMP = 4;

	public const int DP_EVENT_CNT = 0;

	public const int DP_MODE = 1;

	public const int DP_STATE = 2;

	public const int DP_STATECNT = 3;

	public const int DP_ITEM_TYPE = 4;

	public const int DP_ITEM_DATA = 5;

	public const int DP_MONSTER_DATA = 4;

	public const int DP_MONSTER_HP = 5;

	public static int[][] medalParam;

	public const int M_NICONICO = 0;

	public const int M_PUTUP = 1;

	public Vector btmBarMsgList_;

	public const int BTMBARMSG_MODE_ARRIVE = 0;

	public const int BTMBARMSG_MODE_DEPART = 1;

	public bool isDispBtmBar;

	public static int cntDispBtmBar;

	public const int DISPBTMBAR_ANIME = 6;

	private static Vector effBtmBar;

	public const int EFFBTMBAR_POPULAR = 50;

	private static Vector questList;

	private static Vector manyMonsterQuestList;

	private static readonly int[] QUESTDUNGEON_RARE_RATE;

	private static Vector itemList;

	private static Vector itemListRare;

	private static Vector equipList;

	private static Vector equipListRare;

	public const int GETID_ITEM = 0;

	public const int GETID_WEAPON = 1;

	public const int GETID_ARMOUR = 2;

	public const int GETID_ACCESSORY = 3;

	public const int GETID_MONEY = 4;

	public const int GETID_MAX = 5;

	public static readonly int[] GETEQUIP_RATE;

	public static int[][] mpParam;

	public const int TI_M1 = 0;

	public const int TI_M2 = 1;

	public const int TI_M3 = 2;

	public const int TI_M4 = 3;

	public const int TI_KL = 4;

	public const int MPPARAM_MAX = 999;

	public static string MPOT_FUKIDASHI;

	public static readonly string[][] MPOT_FUKIDASHIS;

	public static readonly string[] JOBCHANGE_FUKIDASHIS;

	public static int[] mpotOpenUpParam;

	public const int EOT00 = 0;

	public const int EOT01 = 50;

	public const int EOT02 = 100;

	public static readonly int[][] EVA_OBJTYPE;

	public static readonly string[][] PRESENET_MSG;

	private const float w_upRank = 0.8f;

	private const float w_type = 0.2f;

	private const float w_combi = 0.5f;

	private const float w_itemRank = 0.5f;

	private static int[] gup_ret;

	public static readonly int[] MENTALUP_MEDAL;

	public static readonly int[] MENTALUP_MYHOME;

	public static readonly int[] MENTALUP_JOBCHANGE;

	public const int DUNGEONSEARCH_EFF_TIME = 8;

	private const int BACK_LEFT = -8;

	private const int BACK_RIGHT = 153;

	private const int MONSTER_AX = 7;

	private const int TREASURE_AX = 7;

	public static Vector db_chargeEff;

	public static int DBAR_OY;

	public const int BTMBAR_TYPE_QUEST = 0;

	public const int BTMBAR_TYPE_BAR = 1;

	public const int BTMBAR_TYPE_POPUP = 2;

	public static bool[] isBuildNew;

	public const int CP_TOWNPOPULAR = 0;

	public const int CP_QUEST_NUM = 1;

	public const int CP_TENANTDISCOVER_NUM = 2;

	public const int CP_LV_SUM = 3;

	public const int CP_MYHOME_NUM = 4;

	public const int CP_PUTUP_SUM = 5;

	public const int CP_MAX = 6;

	public const float M_TOWNPOPULAR = 5f;

	public const float M_QUEST_NUM = 300f;

	public const float M_TENANTDISCOVER_NUM = 500f;

	public const float M_LV_SUM = 50f;

	public const float M_MYHOME_NUM = 1000f;

	public const float M_PUTUP_SUM = 10f;

	public static readonly string[][] CPOINT_STR;

	public long[][] clear_point;

	public long ranking_point;

	public const int BA_ACT = 0;

	public const int BA_SEB = 1;

	public const int BA_DIRECT = 2;

	public const int BA_FROM_X = 3;

	public const int BA_TO_X = 4;

	public const int BA_TIME = 5;

	public const int BANIME_ACT_WAIT = 0;

	public const int BANIME_ACT_MOVE = 1;

	public const int BANIME_ACT_JAMP = 2;

	public const int BANIME_PX_LEFT = 74;

	public const int BANIME_PX_CENTER = 120;

	public const int BANIME_PX_RIGHT = 166;

	public const int BANIME_TIME_WAIT = 5;

	public const int BANIME_TIME_MOVE = 12;

	public const int BANIME_TIME_JAMP = 12;

	public const int BANIME_DIS_JAMP = 8;

	public static readonly int[][] BOSS_ANIME_DATA;

	public const int MOA_DIRECT = 0;

	public const int MOA_FROM_X = 1;

	public const int MOA_TO_X = 2;

	public const int MOA_TIME = 3;

	public const int MANIME_TIME_WAIT = 20;

	public const int MANIME_TIME_MOVE = 30;

	public const int MANIME_PX_LEFT = 75;

	public const int MANIME_PX_RIGHT = 98;

	public static readonly int[][] MOVE_DATA;

	public const int MA_PX = 0;

	public const int MA_GOAL_PX = 1;

	public const int MA_DIRECT = 2;

	public const int MA_CNT = 3;

	public const int MA_TIME = 4;

	public const int MA_AREA_LEFT = 5;

	public const int MA_AREA_RIGHT = 6;

	public const int MA_STATE = 7;

	public const int MA_VX = 8;

	public const int MA_MAX = 9;

	public const int MA_START_LEFT = 2000;

	public const int MA_START_RIGHT = 22000;

	public const int MA_VX_MIN = 30;

	public const int MA_VX_MAX = 200;

	public const int MA_STATE_WAIT_NOTDISP = 0;

	public const int MA_STATE_WAIT = 1;

	public const int MA_STATE_MOVE = 2;

	public const int MA_AREA_LEN = 6000;

	public const int MA_WAIT_MIN = 5;

	public const int MA_WAIT_MAX = 60;

	public static int[][] ma_data;

	public static readonly int[] MPOTINDEX;

	private static readonly int[][] MP_LADDER_OFF;

	private static readonly int[][] MP_CHARA_OFF;

	private static readonly int[][] MP_BAR_OFF;

	private static readonly int[][] MP_POT_OFF;

	private static readonly int[][] MP_FIRE_OFF;

	public const int MP_MODE_NORMAL = 0;

	public const int MP_MODE_ITEM = 1;

	public static readonly string[] QUESTJOIN_EVA_STR;

	public static readonly string[] QUESTCONTINUE_EVA_STR;

	public static readonly int[] IMG_DATA;

	public static UserData GetInstance()
	{
		return null;
	}

	public static void PrintOut()
	{
	}

	public static void Update_45v1()
	{
	}

	public static void Update_78v2()
	{
	}

	public static void Update_12v3()
	{
	}

	private UserData()
	{
	}

	public void Init()
	{
	}

	public void CreateMap()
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

	public void NewGame()
	{
	}

	public void Setting()
	{
	}

	public Character2 AppearHuman(int charaIndex, int characterDataId)
	{
		return null;
	}

	public void SetInitPosData(int[] appearAddress, Character2 chara)
	{
	}

	public Character2 AppearMonster(int charaIndex, int monsterDataId, int[] appear_address)
	{
		return null;
	}

	public void Update()
	{
	}

	public void Update_appear()
	{
	}

	public int GetAppearCharaId()
	{
		return 0;
	}

	public void Draw(Graphics g)
	{
	}

	public void Draw_afterZSort(Graphics g)
	{
	}

	public void Set_userPlayerMode()
	{
	}

	public void Update_userPlayerMode()
	{
	}

	public void Draw_userPlayerMode(Graphics g, int frame)
	{
	}

	public static void SetDispPlayerData(int seb, int bodyImg, int animeIndex, int direct, int updateCnt)
	{
	}

	public static void SetDispMonsterData(int seb, int bodyImg, int animeIndex, int direct, int updateCnt)
	{
	}

	public static void DrawDispPlayerZSort(Graphics g, int x, int y)
	{
	}

	public static void DrawDispPlayer(Graphics g, int x, int y)
	{
	}

	public static void DrawDispPlayer(Graphics g, int x, int y, int weaponId, int animeIndex)
	{
	}

	public static void DrawDispMonster(Graphics g, int x, int y, int animeIndex)
	{
	}

	public void SetCollisionPos()
	{
	}

	public int[] GetCollisionData(int retIndex, int collisionId)
	{
		return null;
	}

	public int[] GetCollisionDataWeapon(int retIndex, int collisionId, Character2 human)
	{
		return null;
	}

	public bool IsSelectQuest()
	{
		return false;
	}

	public void SetSelectQuest(Quest quest)
	{
	}

	public void PlaySeMain(int se, int[] cpos)
	{
	}

	public void StartHitEffect(Vector3D charger_pos, Vector3D target_pos, Character2 ef_chara)
	{
	}

	public void ChangeMWState(int state)
	{
	}

	public void UpdateMonthWindow(int monthCnt)
	{
	}

	public void DrawMonthWindow(Graphics g)
	{
	}

	public void SetMWData()
	{
	}

	public void RecordAddMoney(int recordId, int value)
	{
	}

	public void RecordSubMoney(int recordId, int value)
	{
	}

	public void RecordReset()
	{
	}

	public void AddTownPoint(int add)
	{
	}

	public void SubTownPoint(int sub)
	{
	}

	public bool ChPayTownPoint(int value)
	{
		return false;
	}

	public void Update_addTPP()
	{
	}

	public void AddTownPopularPoint(int add, bool popular, int fromId)
	{
	}

	public void AddTownPopularPointNow(int add, bool popular)
	{
	}

	public void StockTownPopularPoint(int add)
	{
	}

	public void BuyItem(ItemData buyItem, Vector buyList)
	{
	}

	public void SellItem(ItemData sellItem, Vector sellList)
	{
	}

	public void PresentItem(ItemData presentItem, Vector presentList)
	{
	}

	public void Collision_proc(Character2 p1, Character2 p2)
	{
	}

	public void Collision()
	{
	}

	public Tenant Proc_buildDungeon(QuestData questData, int treasureLv, int[] appear_address)
	{
		return null;
	}

	public static SubForm SetMedalParam(CharacterData charaData, int up_niconico, int up_putup)
	{
		return null;
	}

	public static SubForm SetMedalParam(CharacterData charaData, int up_niconico, int up_putup, bool medalCelemony)
	{
		return null;
	}

	public void Regist_btmBarMsg(int mode, int charaDataId)
	{
	}

	public void Update_btmBarMsg()
	{
	}

	public void Draw_btmBarMsg(Graphics g)
	{
	}

	public void SetDispBtmBar(bool isStart)
	{
	}

	public void AddEffectBtmBar(int wait, int value)
	{
	}

	public void Update_effectBtmBar()
	{
	}

	public void DrawEffectBtmBar(Graphics g, int oy)
	{
	}

	public Quest GenerateQuest(int quest_type)
	{
		return null;
	}

	public Quest GenerateQuest(int quest_type, QuestData questData)
	{
		return null;
	}

	public QuestData GetStartQuest(int quest_type)
	{
		return null;
	}

	public int[][] GetQuestItemList(int treasureLv, int treasureNum, int typeQuest)
	{
		return null;
	}

	public void Update_residentFlg(bool popUp)
	{
	}

	public static void SetMPotParam(ItemData itemData)
	{
	}

	public void SubMagicPotPoint(MagicPotRecipe mpotRecipe)
	{
	}

	public bool ChPayMagicPotPoint(MagicPotRecipe mpotRecipe)
	{
		return false;
	}

	public int GetGameStartWeekNum()
	{
		return 0;
	}

	public int IsOpenMPotDevelWindow()
	{
		return 0;
	}

	public void OpenMPotDevelWindow()
	{
	}

	public void OpenMPotDevelWindowSetParam(int[] upParam, int useMaterialNum)
	{
	}

	public void Test_charaParam(int eva, int mode)
	{
	}

	public void Test_monsterParam(int eva, int mode)
	{
	}

	public int GetUpParamEva(int nowRank, int nextRank, int jobType, int objType)
	{
		return 0;
	}

	public int GetUpParamEva_Item(int combi, int itemRank)
	{
		return 0;
	}

	public int[] GetUpParamutUpAndNicoNico(int eva)
	{
		return null;
	}

	public string GetUpParamMsg(int eva)
	{
		return null;
	}

	public int GetUpParamIndex(int eva)
	{
		return 0;
	}

	public void DungeonBar_update()
	{
	}

	public void DungeonBar_draw(Graphics g)
	{
	}

	public int GetOyBtmBar(int type)
	{
		return 0;
	}

	public void SetDungeonBarChargeEff(Character2 chara)
	{
	}

	public bool ChEventFlg(int id)
	{
		return false;
	}

	public void OnEventFlg(int id)
	{
	}

	public void OffEventFlg(int id)
	{
	}

	public void Quit_quest()
	{
	}

	public void UpQuestRank()
	{
	}

	public int GetMyHomeTax()
	{
		return 0;
	}

	public void RefreshNewEquip()
	{
	}

	public void RefreshNewEquipParts(int id)
	{
	}

	public void RefreshNewItem()
	{
	}

	public void RefreshNewQuest()
	{
	}

	public void RefreshNewTenantData()
	{
	}

	public bool IsExistShopSeeItem()
	{
		return false;
	}

	public bool IsExistShopSeeTenant()
	{
		return false;
	}

	public bool IsExistAsEventNew()
	{
		return false;
	}

	public void SetIsExistBuildNew()
	{
	}

	public bool IsExistBuildNew()
	{
		return false;
	}

	public bool IsExistCharaNew()
	{
		return false;
	}

	public bool IsExistQuestNew()
	{
		return false;
	}

	public bool IsExistItemNew()
	{
		return false;
	}

	public bool IsExistEquipNew()
	{
		return false;
	}

	public void Draw_townPopular(Graphics g)
	{
	}

	public void SetClearPoint()
	{
	}

	public void SetContinueGameData()
	{
	}

	public void ReflectContinueGameData()
	{
	}

	public void RotateTestPlayParam()
	{
	}

	public void AddTestPlayerParam(int tppId, int addValue)
	{
	}

	public void Draw_bossAppear(Graphics g, MonsterData monsterData, int temp_frame)
	{
	}

	public void Draw_charaInfoChara(Graphics g, Character2 chara, CharacterData charaData, int temp_frame)
	{
	}

	public void Init_ma()
	{
	}

	public void ChangeMAState(int index, int state)
	{
	}

	public void Update_ma()
	{
	}

	public void Draw_ma(Graphics g, MonsterData monsterData, int frame)
	{
	}

	public void Draw_townRankUp(Graphics g, int frame_, int frame2_, int page_, Vector ary1)
	{
	}

	private void DispCurryHumans(Graphics g, int layer, Vector ary1, int frame_, int frame2_)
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

	public void RefreshMonthDieMData()
	{
	}

	public void RegistMonthDieMData(MonsterData monsterData)
	{
	}

	public void StockShopItem()
	{
	}

	public int GetTenantRootNum()
	{
		return 0;
	}

	public bool ProcChaseCommandFromInfoWindow(CharacterData charaData)
	{
		return false;
	}

	public Character2 GetCharaInTownFromCharaInfoWindow(CharacterData charaData)
	{
		return null;
	}

	public bool IsHaveRecoverItem()
	{
		return false;
	}

	public void Draw_charaPowerBarToSubForm(Graphics g, int dx, int dy, ItemData itemData_, Character2 chara, bool eff, int frame_)
	{
	}

	public void DrawMagicIconName(Graphics g, int type, int x, int y)
	{
	}

	public void Draw_mporThrow(Graphics g, int frame)
	{
	}

	public void Draw_tenantStrength(Graphics g, TenantData tenantData, int frame, bool dispCombi)
	{
	}

	public void Draw_mentalUp(Graphics g, int page, int pageCnt, CharacterData temp_charaData)
	{
	}

	public void Draw_charaPutUpBonus(Graphics g, CharacterData charaData, int frame, int index)
	{
	}

	public void Draw_charaItemBonus(Graphics g, CharacterData charaData, int frame, int type)
	{
	}

	public void Draw_develMPot(Graphics g, int frame)
	{
	}

	public void Draw_magicPot(Graphics g, int ox, int oy, int mpId, int updateFrame, int speed, int mode)
	{
	}

	public void Draw_mpotAnime(Graphics g, ItemData temp_itemData, int frame1, int frame2)
	{
	}

	public void Draw_tenantStrenBonus(Graphics g, TenantData temp_tenantData, Vector ary1, int frame, int frame2, int page)
	{
	}

	public bool ChTenantStrenBonusWindow(Tenant tenant)
	{
		return false;
	}

	public int GetQuestJoinCommentIndex(QuestData questData)
	{
		return 0;
	}

	public int GetQuestContinueCommentIndex(Quest quest, QuestData questData)
	{
		return 0;
	}

	public void Draw_presentSelectItem(Graphics g, int select_, int page_, CharacterData charaData_, Vector[] arys, int scrollValue_, SubForm form)
	{
	}

	public void Draw_twoFaceCharaIcon(Graphics g, int dx1, int dx2, int dy, int data1, int data2)
	{
	}

	private void Draw_dungeonBarRightBack(Graphics g, int dx, int dy, int w)
	{
	}

	public bool Jp()
	{
		return false;
	}

	public bool En()
	{
		return false;
	}

	public void PushFontSize(Graphics g, int size)
	{
	}

	public void BackFontSize(Graphics g)
	{
	}
}
