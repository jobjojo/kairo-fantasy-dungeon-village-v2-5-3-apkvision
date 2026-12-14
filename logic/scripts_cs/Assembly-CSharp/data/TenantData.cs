using game;
using java.io;
using java.util;
using kairo.unity.ui;
using main;

namespace data;

public class TenantData : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	public string name_;

	public int icon_;

	public int type_;

	public int role_;

	public int distinctionIndex_;

	public int specialEffect_;

	public int specialValue_;

	public int category_;

	public int mapchipDataId_;

	public int mapchipPattern_;

	public int mapchipIndex_;

	public int buyCost_;

	private int buildCost_;

	public int buildTime_;

	public int[][] xls_tenantParam_;

	public int[] lvUpNum_;

	public int useTime_;

	public int[] effectAroundTenantType_;

	public int[] effectAroundTenantValue_;

	public int[] effectTUseType_;

	public int[] effectTUseValue_;

	public string explain_;

	public int[] serviceData_;

	public int sellTownRank_;

	public int[][] execsScript_;

	public int[] presentItemType_;

	public int lv_;

	public int haveNum_;

	public int[] tenantParam_;

	public int[] tenantParamTUseUp_;

	public int tenantUserNum_;

	public bool isLvUp_;

	public bool isResident_;

	public int build_townPopular;

	public bool isShopSee;

	public bool isBuildNow;

	public int tenantNum_;

	public const int STATE_UNFINDED = 0;

	public const int STATE_NOTHAVE = 1;

	public const int STATE_HAVE = 2;

	public const int FLAG_INIT = 1;

	public const int FLAG_INIT_NEW = 2;

	public const int FLAG_BUILDABLE = 4;

	public const int FLAG_FENCE = 8;

	public const int FLAG_OUTTOWN = 16;

	public const int FLAG_INVERSION = 32;

	public const int FLAG_BUILDANIME = 64;

	public const int FLAG_MYHOME = 128;

	public const int FLAG_ROOT_SCHOOL = 256;

	public const int FLAG_ROOT_MAGIC = 512;

	public const int FLAG_ROOT_MUSEUM = 1024;

	public const int FLAG_ROOT_CIRCUS = 2048;

	public const int FLAG_ROOT_SORD = 4096;

	public const int FLAG_ROOT_BOW = 8192;

	public const int FLAG_ROOT_SWEET = 16384;

	public const int FLAG_ROOT_CASINO = 32768;

	public const int FLAG_ROOT_CASTLE = 65536;

	public const int FLAG_JB_SALE = 131072;

	public const int FLAG_JB_COCK = 262144;

	public const int FLAG_CURSOR_RECT03 = 524288;

	public static TenantData tenantData_road;

	public static TenantData tenantData_plain;

	public static TenantData tenantData_sea;

	public static TenantData tenantData_canon;

	public static TenantData tenantData_gateLeft;

	public static TenantData tenantData_entranceLeft;

	public static Vector tenantData_dungeons;

	public static Vector tenantData_myhomes;

	public static int tenantBuildId;

	public static int tenantBuildMode;

	public static int tenantBuildInversion;

	public static int[] firstSelectAddress;

	public const int TBMODE_B_TENANT = 0;

	public const int TBMODE_B_ROAD1 = 1;

	public const int TBMODE_B_ROAD2 = 2;

	public const int TBMODE_D_TENANT = 3;

	public const int TBMODE_D_ROAD1 = 4;

	public const int TBMODE_D_ROAD2 = 5;

	public const int TBMODE_M_TENANT1 = 6;

	public const int TBMODE_M_TENANT2 = 7;

	public static string tbmode_helpMsg;

	public static int tbmode_helpMsgCnt;

	public static readonly string[] TBMODE_HELPMSGS;

	public const string TBMODE_HELPMSG_OUTMAP = "マップ内を選択してください";

	public const string TBMODE_HELPMSG_OUTTOWN = "街内を選択してください";

	public const string TBMODE_HELPMSG_EXISTTENANT = "建設物があります";

	public const string TBMODE_HELPMSG_NOMONEY = "お金が足りません";

	public const string TBMODE_HELPMSG_NOTSELECT = "そこは建設できません";

	public const string TBMODE_HELPMSG_DESTRUCT = "撤去しました";

	public const string TBMODE_HELPMSG_BUILD = "建設しました";

	public const string TBMODE_HELPMSG_BUILD_ROAD = "道を敷きました";

	public const int TENANTID_DESTRUCT = -1;

	public const int TENANTID_MOVE = -2;

	public const int TYPE_ELSE = 0;

	public const int TYPE_DUNGEON = 1;

	public const int TYPE_MAPOBJ = 2;

	public const int TYPE_TENANT = 3;

	public const int TYPE_ENTRANCE1 = 4;

	public const int TYPE_ENTRANCE2 = 5;

	public const int TYPE_ROAD = 6;

	public const int TYPE_PLAIN = 7;

	public const int TYPE_GIMMICK = 8;

	public const int TYPE_ITEMCOLLECT = 9;

	public const int TYPE_SEA = 10;

	public const int TYPE_BACK = 11;

	public const int TYPE_MYHOME = 12;

	public const int TYPE_RESIDENT = 13;

	public const int ROLE_OBJ = 0;

	public const int ROLE_TENANT = 1;

	public const int ROLE_INN = 2;

	public const int ROLE_RETURN = 3;

	public const int ROLE_OUTTOWN = 4;

	public const int ROLE_DUNGEON = 5;

	public const int ROLE_GIMIC = 6;

	public const int ROLE_ITEMCOLLECT = 7;

	public const int ROLE_FORT = 8;

	public const int ROLE_MYHOME = 9;

	public const int ROLE_RESIDENT = 10;

	public const int ROLE_MAX = 11;

	public static readonly string[] ROLE_NAME;

	public const int DISTINCTION_WEAPON = 1;

	public const int DISTINCTION_FORT = 2;

	public const int DISTINCTION_CANNON = 3;

	public const int DISTINCTION_ARMOUR = 4;

	public const int DISTINCTION_ACCESSORY = 5;

	public const int DISTINCTION_RESIDENT = 6;

	public const int SPEFF_RECOVER = 1;

	public const int CATEGORY_TENANT = 0;

	public const int CATEGORY_OBJECT = 1;

	public const int CATEGORY_GETITEM = 2;

	public const int TENANTINFO_TYPE_MYHOME = 0;

	public const int TENANTINFO_TYPE_EQUIP = 1;

	public const int TENANTINFO_TYPE_RESIDENT = 2;

	public const int TENANTINFO_TYPE_TENANT = 3;

	public const int TENANTINFO_TYPE_PLANT = 4;

	public const int TENANTINFO_TYPE_INN = 5;

	public const int TENANTLV_MIN = 1;

	public const int TENANTLV_MAX = 5;

	public const int COST_DESTRUCT = 0;

	public const int COST_MOVE = 300;

	public static readonly int[][][] SETPATTERN_MAPCHIP;

	public static readonly int[][][][] SETMAPCHIP_ADDRESS;

	public static readonly int[][][][] CHMAPCHIP_ADDRESS;

	public static readonly int[] SETMAPCHIP_SIZE;

	public static readonly int[][] TENANT_POS_OFFSET;

	public const int INN_USETIME = 200;

	public static readonly int INN_RECOVERTIME;

	public static readonly string[] TENANTITEM_NAME;

	public const int PARAMID_PRICE = 0;

	public const int PARAMID_QUALITY = 1;

	public const int PARAMID_CHARM = 2;

	public const int PARAMID_MAX = 3;

	public const int TP_PRICE = 0;

	public const int TP_QUALITY = 1;

	public const int TP_CHARM = 2;

	public const int TP_UPKEEP = 3;

	public const int TP_MAX = 4;

	public const int BUILDTP_TENANT = 20;

	public const int BUILDTP_PLANT = 30;

	public const int BONUS_ROAD_CHARM = 2;

	public static int[] effect_pos;

	private static int[] RD_ADDRESS1;

	private static int[] RD_ADDRESS2;

	private static int[] RO_SPOS;

	private static int[] RD_CPOS;

	private static int[] RD_ADDRESS_EFFECT;

	public static int[][] tenantItemParam;

	public static int[] tenantItemTUserUp;

	public static int tenantItemCombi;

	public const int TI_PRICE = 0;

	public const int TI_QUALITY = 1;

	public const int TI_CHARM = 2;

	public const int TICOMBI_NORMAL = 0;

	public const int TICOMBI_FAIL = 1;

	public const int TICOMBI_SUCCESS = 2;

	public const int TICOMBI_ALL0 = -1;

	public const float COMBIRATE_SUCCESS = 2f;

	public const float COMBIRATE_FAIL = 0.5f;

	public const int LIMIT_RATE = 3;

	private const int JBBONUS_RATE1 = 20;

	private const int JBBONUS_RATE2 = 10;

	public static Tenant copyMoveTenant;

	public const int EQUIPSTOCK_WEAPON = 0;

	public const int EQUIPSTOCK_ARMOUR = 1;

	public const int EQUIPSTOCK_ACCESSORY = 2;

	public TenantData()
	{
	}

	public TenantData(string src)
	{
	}

	public void Init()
	{
	}

	public void Load(string src)
	{
	}

	public static void Load2()
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public void NewGame()
	{
	}

	public void ChangeState(int state)
	{
	}

	public void LvUp()
	{
	}

	public void SetLv(int lv)
	{
	}

	public bool IsNew()
	{
		return false;
	}

	public static Tenant Build(int[] address, int tenantDataId, int inversion, bool mapRefresh, bool processBuild)
	{
		return null;
	}

	public static void BuildBackObj(int[] address, int tenantDataid)
	{
	}

	public static void BuildBackObj(int[] address, int tenantDataId, bool mapRefresh)
	{
	}

	public static int BuildRoad(int[] address, int tenantDataid)
	{
		return 0;
	}

	public static int BuildRoad(int[] address_end, int tenantDataId, bool mapRefresh, bool isOutOK)
	{
		return 0;
	}

	public static void Draw_roadDestructLine(Graphics g, int[] address_end)
	{
	}

	public static void BuildRoadFirstSelect(int[] address)
	{
	}

	public static void DestructTenant(int[] address, bool effect)
	{
	}

	public static int DestructRoad(int[] address_end)
	{
		return 0;
	}

	public static void DestructRoadFirstSelect(int[] address)
	{
	}

	public static void MoveTenant(int[] address_start, int[] address_end)
	{
	}

	public static void MoveTenantFirstSelect(int[] address)
	{
	}

	public static void ChangeTBMode(int nextMode)
	{
	}

	public static void SetHelpMsg(string helpMsg)
	{
	}

	public static void SetHelpMsgInit()
	{
	}

	public static void UpdateHelpMsg()
	{
	}

	public static void SetTenantItemParam(TenantData tenantData, ItemData itemData, Tenant tenant)
	{
	}

	public static void SetTenantLvUpParam(TenantData tenantData, Tenant tenant)
	{
	}

	public static void UpdateTenantAroundBonus(bool effect)
	{
	}

	public static void GetTenant(int tenantDataId)
	{
	}

	public static void ReleaseTenant(int tenantDataId)
	{
	}

	public static void EnumerateMyHomeChara(Vector out_list)
	{
	}

	public static void SetMyHomeParam(Tenant myHome, CharacterData charaData)
	{
	}

	public static void RemoveMyHomeParam(Tenant myHome)
	{
	}

	public int GetTenantParam(int TP_INDEX)
	{
		return 0;
	}

	public int GetTenantParamAndBonus(int TP_INDEX, Tenant tenant)
	{
		return 0;
	}

	public int GetTenantParamLimit(int TP_INDEX)
	{
		return 0;
	}

	public int GetNextLvUpNum()
	{
		return 0;
	}

	public void AddTenantUserNum()
	{
	}

	public void UpdateTenantParam()
	{
	}

	public void UpdateTenantParam(int[] tenantParamTUserUp)
	{
	}

	public static void UpdateAllTenantParam()
	{
	}

	public static void ProcMoveTenant1(Tenant src_tenant)
	{
	}

	public static void ProcMoveTenant2(Tenant dst_tenant)
	{
	}

	public static void SetBuildTownPopular(Tenant tenant, TenantData tenantData)
	{
	}

	public static void SetDestructTownPopular(Tenant tenant)
	{
	}

	public static void UpdateTownPopular()
	{
	}

	public int GetBuildCost()
	{
		return 0;
	}

	public static void SetNewEquipStock(int equipStock_id)
	{
	}
}
