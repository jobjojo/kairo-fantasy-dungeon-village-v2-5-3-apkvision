using game;
using java.io;
using java.util;
using main;

namespace data;

public class WeaponData : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	public string name_;

	public int icon_;

	public int imgId_;

	public int rootType_;

	public int rankQuest_;

	public int chargeType_;

	public int length_;

	public int chargeNumMax_;

	public int missRateMin_;

	public int missRateMax_;

	public int price_;

	public int[] eq_param_;

	public int presentType_;

	public int older_;

	public int haveNum_;

	public const int FLAG_INIT = 1;

	public const int FLAG_QUEST = 2;

	public const int FLAG_MPOT = 4;

	public const int FLAG_MYHOME = 8;

	public const int FLAG_INIT_QUEST = 16;

	public const int FLAG_GREATSORD = 32;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int EQP_HP = 0;

	public const int EQP_CHARGE = 1;

	public const int EQP_PROTECT = 2;

	public const int EQP_MAGIC = 3;

	public const int EQP_MAX = 4;

	public const int TYPE_SLASH = 0;

	public const int TYPE_BOW = 1;

	public const int TYPE_SPEAR = 2;

	public const int TYPE_GREATSWORD = 3;

	public static string[] WEAPON_TYPE_NAME;

	public static int[][][][] WEAPON_WALK_POS;

	public static int[][][][] WEAPON_SLASH_POS;

	public static int[][][][] WEAPON_SPEAR_POS;

	public static int[][][][] WEAPON_MAGIC_POS;

	public static int[] WEAPON_SEB;

	public static int[] WEAPON_CHARGE_SEB;

	public static int MAGIC_LENGTH;

	public static int MAGIC_LENGTH_ADDRESS;

	public static int[][] WEAPON_CHARGEROLL_TIME;

	public static int[][][] WEAPON_DEPTH;

	public static int[][][] EFSLASH_POS;

	public static int[] EFSLASH_F;

	public static WeaponData initQuestWeapon;

	private static Vector buyListRankUp;

	private static Vector buyListRankSame;

	private static Vector buyList;

	public WeaponData()
	{
	}

	public WeaponData(string src)
	{
	}

	public void Load(string src)
	{
	}

	public void NewGame()
	{
	}

	public void Init()
	{
	}

	public void ChangeState(int state)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public static int GetBuyItemDataId(int distinctionIndex, CharacterData buyer)
	{
		return 0;
	}

	public static int GetBuyItemDataId(int distinctionIndex, CharacterData buyer, int slot)
	{
		return 0;
	}

	public int GetPresentPrice()
	{
		return 0;
	}
}
