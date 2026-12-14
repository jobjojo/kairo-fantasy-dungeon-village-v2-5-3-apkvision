using data;
using java.io;
using java.util;
using kairo.unity.ui;
using main;

namespace game;

public class Tenant
{
	public AppData apdat_;

	private UserData udat_;

	public int uid_;

	public int tenantUId_;

	public int tenantDataId_;

	public int state_;

	public int stateCnt_;

	public int dungeonCnt_;

	public int dungeonCntMax_;

	public int dungeonProgressEva_;

	public int dungeonProgressEvaPri_;

	public Vector dungeonObjList_;

	public int treasureLv_;

	public int build_townPopular;

	public int flag_;

	public Vector tenantUserList_;

	public Vector tenantFukidashi;

	public int inversion_;

	public int[] baseAddress_;

	public int[] bonusValue_;

	public int myHomeCharaDataId_;

	public int firstMyHome_;

	public int[][] records_;

	public Vector tenantBonusList_;

	public int buildTime_;

	public int[] strenBonusData;

	public Mapchip[] mapchips_;

	public int[] loadData_tenantUserList_;

	public int tenantNum_;

	public const int STATE_BUILD = 0;

	public const int STATE_NORMAL = 1;

	public const int STATE_FADEOUT = 2;

	public const int FLG_NOT_GOTHROUGH = 1;

	public const int DUNGEON_DISP_TIME = 56;

	public const int DUNGEON_DISP_ANIME_TIME = 26;

	public const int DUNGEON_POINT_MAX = 1000;

	public const int DUNGEON_POINT_ADD = 142;

	public const int DUNGEON_LV_MIN = 1;

	public const int DUNGEON_LV_MAX = 9;

	public const int TFP_TYPE = 0;

	public const int TFP_CNT = 1;

	public const int TSTRENBONUS_ITEM = 0;

	public const int TSTRENBONUS_MONTH = 1;

	public const int TSTRENBONUS_MAX = 2;

	public const int TSTRENBONUS_ITEMNUM = 5;

	public const int TSTRENBONUS_MONTHNUM = 36;

	public static readonly int[] EFF_TENANT_OPEN_TIME;

	public static readonly int[] EFF_TENANT_TEFF_UP_TIME;

	public static readonly int[] EFF_TENANT_TEFF_DOWN_TIME;

	public const int TF_TYPE_OPEN = 0;

	public const int TF_TYPE_UP_PRICE = 1;

	public const int TF_TYPE_UP_QUALITY = 2;

	public const int TF_TYPE_UP_CHARM = 3;

	public const int TF_TYPE_DOWN_PRICE = 4;

	public const int TF_TYPE_DOWN_QUALITY = 5;

	public const int TF_TYPE_DOWN_CHARM = 6;

	public const int TF_TYPE_EQUIP_STOCK = 7;

	public static readonly int[] TF_END_TIME;

	public int[] old_bonusValue_;

	public bool flg_bonus_;

	public static readonly int[][] TF_DAT;

	public static readonly int[][] TF_DAT2;

	private static int[] temp_cpos;

	private const int LVUP_ONE_TIME = 15;

	private const int LVUP_ONE_JAMPTIME = 10;

	private const int RESIDENT_ONE_TIME = 15;

	private const int RESIDENT_ONE_JAMPTIME = 10;

	private static readonly int[] MYHOME_TIME;

	private static readonly int[] MYHOME_FRAME;

	private static readonly int[][] MYHOME_OFF;

	private static int[] temp_centerSpos;

	public void Init(int tenantDataId, int[] baseAddress)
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

	public void Draw(Graphics g)
	{
	}

	public void Draw_dungeonMeter(Graphics g, int dx, int dy)
	{
	}

	public static int GetDungeonSearchRate(int value)
	{
		return 0;
	}

	public void ChangeState(int nextState)
	{
	}

	public static int GetUniqueId()
	{
		return 0;
	}

	public static int GetTenantDataUniqueId(int tenantDataId)
	{
		return 0;
	}

	public bool IsDungeon()
	{
		return false;
	}

	public void Update()
	{
	}

	public void Update_fukidashi()
	{
	}

	public void AddTenantUseHuman(Character2 human)
	{
	}

	public void RemoveTenantUseHuman(Character2 human)
	{
	}

	public TenantData GetTenantData()
	{
		return null;
	}

	public int[] GetCenterSpos()
	{
		return null;
	}

	public string GetDungeonName()
	{
		return null;
	}

	public void RegistFukidashi(int type)
	{
	}

	public void RegistFukidashi(int type, int index)
	{
	}

	public void RecordAddMoney(int value)
	{
	}

	public void RecordSubMoney(int value)
	{
	}

	public void RecordReset()
	{
	}

	public int GetRecordIncome()
	{
		return 0;
	}
}
