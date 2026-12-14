using game;
using java.io;
using java.util;
using main;

namespace data;

public class CharacterData : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	private string name_;

	public int gender_;

	public int init_jobId_;

	public int[][] initLv_;

	public int init_putUp_;

	public int needMyHomeHeart_;

	public int needMyHomeCost_;

	public int[][] execsScript_;

	public int[][] execsScriptHope_;

	public int[] init_equipDataId_;

	public int[] init_baseParam_;

	public int comeBackMonth_;

	public bool[] magicLearn_;

	public int jobId_;

	public int putUp_;

	public int[] equipDataId_;

	public int[] equipParam_;

	public int[] baseParam_;

	public int[] jobAddParam_;

	public int[] tenantAddParam_;

	public int[] equipDataIdMonth_;

	public int[] year_record_;

	public int niconicoValue_;

	public int[] myHouse_;

	public int medalNum_;

	public int monsterMoney_;

	public int taxMoney_;

	public int quest_nockOutNum_;

	public int quest_downNum_;

	public int monsterDieExp_;

	public int monsterDieNum_;

	public int exp_;

	public int[] lv_;

	public int stockExp_;

	public int stockExpCnt_;

	public bool stockExpLvUp_;

	public bool[] magic_;

	public int[] jobChangeNum_;

	public const int DATA_NONE = -1;

	public const int LV_MIN = 1;

	public const int LV_MAX = 10;

	public const int PUTUP_MIN = 0;

	public const int PUTUP_MAX = 100;

	public const int NICONICO_MIN = 0;

	public const int NICONICO_MAX = 100;

	public const int NICONICO_MYHOMETERM = 50;

	public static int NOCKBACK_HPRATE;

	public const int YEARRECORD_M_NOCKNUM = 0;

	public const int YEARRECORD_TOWNPOINT = 1;

	public const int YEARRECORD_MONEY = 2;

	public const int YEARRECORD_END = 3;

	public const int MYHOME_STATE_YET = 0;

	public const int MYHOME_STATE_HAVE = 1;

	public const int MYHOME_STATE_NOTHAVE = 2;

	public const int MHP_AX = 0;

	public const int MHP_AY = 1;

	public const int MHP_STATE = 2;

	public const int MHP_HOUSELV = 3;

	public const int MHP_MAX = 4;

	public static int STOCKEXP_WAIT;

	public static int STOCKEXP_CNTANIME;

	public static int STOCKEXP_WAIT2;

	public static int STOCKEXP_ENDTIME;

	public static int STOCKEXP_EXPWAIT;

	public static int STOCKEXP_EXPTIME;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int FLAG_INIT = 1;

	public const int FLAG_JOINQUEST = 2;

	public const int FLAG_FIRST_HOPEMYHOME = 4;

	public const int FLAG_FIRSTCHARA = 8;

	public const int BP_HP = 0;

	public const int BP_CHARGE = 1;

	public const int BP_DEX = 2;

	public const int BP_DEFFENCE = 3;

	public const int BP_MAGIC = 4;

	public const int BP_LUCK = 5;

	public const int BP_MAX = 6;

	public static readonly string[] BP_NAME;

	public const int EP_HP = 0;

	public const int EP_CHARGE = 1;

	public const int EP_DEFFENCE = 2;

	public const int EP_MAGIC = 3;

	public const int EP_MAX = 4;

	public static readonly string[] EP_NAME;

	public static readonly string[] EQUIP_NAME;

	public const int EPID_WEAPOM = 0;

	public const int EPID_ARMOUR1 = 1;

	public const int EPID_ARMOUR2 = 2;

	public const int EPID_ACCESSORY = 3;

	public const int EQUIP_NONE = -1;

	public const int EQUIP_NONE_ICON = 7;

	public const int MP_FIRE = 0;

	public const int MP_ICE = 1;

	public const int MP_LIGHT = 2;

	public const int MP_RECOVER = 3;

	public const int MP_MAX = 4;

	public static readonly string[] MAGIC_NAME;

	public static readonly string[] MAGIC_NUM_EXPLAIN2;

	public const int PRESENT_WEAPON = 0;

	public const int PRESENT_ARMOUR1 = 1;

	public const int PRESENT_ARMOUR2 = 2;

	public const int PRESENT_ACCESSORY = 3;

	public const int PRESENT_ITEM = 4;

	public const int PRESENT_MAX = 5;

	public static readonly int[] PRESENT_ICON;

	public static readonly int[] PRESENT_ICON_W;

	public static readonly int[] PRESENT_ICON_W_EN;

	public static Vector nightList_;

	public static Vector magicList_;

	public static int APPEAR_TEST;

	public const int EQUIPDATAIDMONTH_NUM = 6;

	public static readonly string[] GENDER_STR;

	public static readonly string[] INIT_NAME;

	public const int TAXRATE_NORMAL = 30;

	public const int TAXRATE_JBONUS = 60;

	public const int MONSTEREXP_RATE_STOCK = 50;

	public const int MONSTEREXP_RATE_AVERRAGE = 50;

	public int contribute_;

	public int questJoinCost_;

	public int asEventOldParam_;

	public int[][] jobAddEParam;

	public int townOutMonth_;

	public const int RUP_ACTID_INN = 0;

	public const int RUP_ACTID_SHOP = 1;

	public const int RUP_ACTID_ENEMY = 2;

	public static readonly int[][] RUP_VELU;

	private static ArmourData[] temp_armourData;

	private static AccessoryData temp_accessoryData;

	private const float W_TP = 0.5f;

	private const float W_MO = 0.5f;

	public static int[][][] charaEquipParam;

	public static int[][] charaJobParam;

	public const int AURA_START_QUEST = 0;

	public const int AURA_START_BATTLE = 1;

	public const int AURA_RATE_MAX_QUEST = 20;

	public const int AURA_RATE_MAX_BTTLE = 12;

	public const int AURA_EF_DAMAGE = 0;

	public const int AURA_EF_CHARGENUM = 1;

	public const int AURA_EF_DEFFENCE = 2;

	public const int AURA_EF_DUNGEON = 3;

	public const int AURA_EF_SPEED = 4;

	public static readonly float[] AURA_EF_MULTI;

	public static Vector jobAddList;

	public static int[] jobAddEParam_pri;

	public static int[] jobAddEParam_next;

	public static int[][] jobAddEParam_sub;

	public CharacterData()
	{
	}

	public CharacterData(string src)
	{
	}

	public void Init()
	{
	}

	public void Load(string src)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public void UpdateBattleParam()
	{
	}

	public void UpdateBattleParam(int putUpBonus, int jobId)
	{
	}

	public void DispLog_param()
	{
	}

	public static void SetWeapon(Character2 chara, CharacterData charaData, int weaponId)
	{
	}

	public static void SetArmour(Character2 chara, CharacterData charaData, int slot, int armourId)
	{
	}

	public static void SetJob(CharacterData charaData, int jobId)
	{
	}

	public JobData GetJob()
	{
		return null;
	}

	public WeaponData GetWeapon()
	{
		return null;
	}

	public ArmourData[] GetArmour()
	{
		return null;
	}

	public AccessoryData GetAccessory()
	{
		return null;
	}

	public int GetMaxHp()
	{
		return 0;
	}

	public void SetLv(int lv)
	{
	}

	public bool LvUp()
	{
		return false;
	}

	public bool AddExp(int add_exp, bool addLvUpPopUp)
	{
		return false;
	}

	public static int GetNextLvUpExp(int nowLv, JobData jobData)
	{
		return 0;
	}

	public int GetLv()
	{
		return 0;
	}

	public void NewGame()
	{
	}

	public void ChangeState(int state)
	{
	}

	public int GetSalary()
	{
		return 0;
	}

	public void AddYearRecordPoint(int recordId, int value)
	{
	}

	public void ResetYearRecord()
	{
	}

	public static void SetContributeParam()
	{
	}

	public static void AddNicoNicoValue(TenantData tenantData, Character2 chara, bool popular, Tenant tenant)
	{
	}

	public void AddNicoNico(int add)
	{
	}

	public void AddPutUp(int add)
	{
	}

	public void RegistEvent(bool isInTown, int type, int[] value)
	{
	}

	public static bool Proc_eventStart(Character2 chara)
	{
		return false;
	}

	public void ChangeMyHomeState(int state)
	{
	}

	public void AddTUseValue(int addType, int addValue)
	{
	}

	public void StockExp(int wait, int exp)
	{
	}

	public void UpdateStockExp(Character2 chara)
	{
	}

	public static void SetCharaPutUpParam(CharacterData charaData, int oldPutUp, int nextPutUp)
	{
	}

	public static void SetCharaEquipParam(CharacterData charaData, int[] equipDataId, int[] nextEquipDataId)
	{
	}

	public static void SetCharaJobParam(CharacterData charaData, JobData nextJobData)
	{
	}

	public static void SetCharaPresentItemParam(CharacterData charaData, ItemData itemData)
	{
	}

	public static void Aura_chStart(int startType, Character2 chara)
	{
	}

	public static int Aura_getEffect(int efType, int value, Character2 chara)
	{
		return 0;
	}

	public void SetQuestJoinCost()
	{
	}

	public void SetDungeonChargeNum(Character2 chara)
	{
	}

	public void InitQuestParam()
	{
	}

	public void StockMonsterExp(MonsterData monsterData)
	{
	}

	public void InitStockMonsterExp()
	{
	}

	public void SetLvUpJobParam()
	{
	}

	public string GetName()
	{
		return null;
	}

	public void SetName(string name)
	{
	}
}
