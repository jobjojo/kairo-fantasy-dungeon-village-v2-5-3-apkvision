using game;
using java.io;
using java.util;
using main;

namespace data;

public class MonsterData : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	public string name_;

	public int size_;

	public int auraSize_;

	public int sizeIndex_;

	public int shadowFrame_;

	public int monsterRank_;

	public int hp_;

	public int charge_;

	public int deffence_;

	private int exp_;

	public int townPoint_;

	public int dungeonHp_;

	private int dropMoney_;

	public string explain_;

	public int[][] execsScript_;

	public int dieCnt_month_;

	public int dieCnt_total_;

	public int dieCnt_total2_;

	public int nockOutNum_;

	public bool isAppearWindow_;

	public int faceIconSeb_;

	public const int FLAG_INIT = 1;

	public const int FLAG_DOSUKOI = 2;

	public const int FLAG_BOSS = 4;

	public const int SIZE_S = 0;

	public const int SIZE_M = 1;

	public const int SIZE_L = 2;

	public const int SIZE_LL = 3;

	public const int SIZE_NUM = 4;

	public static int MCL_S;

	public static int MCL_M;

	public static int MCL_L;

	public static int MCL_LL;

	public static int[] MONSTER_CHARGE_LENGTH;

	public static int[] MONSTER_CHARGE_INTARGET;

	public static int MONSTER_CHARGE_SPACE;

	public static readonly int[] MONSTER_IMGW;

	public static readonly int[] MONSTER_IMGH;

	public static int[] MONSTER_CHARGE_DAMAGE;

	public static Vector monsters_s;

	public static Vector monsters_m;

	public static Vector monsters_l;

	public static Vector monsters_ll;

	public static Vector[] monsters_rank;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int NEXT_MONSTER_APPEAR_CNT = 8;

	public static readonly int[][] MONSTER_FACE_SEB;

	public const int ACTTYPE_NORMAL = 0;

	public const int ACTTYPE_GOTOWN = 1;

	public const int ACTTYPE_WAIT = 2;

	public const int ACTTYPE_BOSSAROUND = 3;

	public const int ACTTYPE_CANNON = 4;

	public const int AURA_EF_DAMAGE = 0;

	public const int AURA_EF_DEFFENCE = 1;

	public static readonly float[] AURA_EF_MULTI;

	public static void SetMonsterChargeData()
	{
	}

	public MonsterData()
	{
	}

	public MonsterData(string src)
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

	public static int Aura_getEffect(int efType, int value, Character2 monster)
	{
		return 0;
	}

	public int GetExp()
	{
		return 0;
	}

	public int GetDropMoney()
	{
		return 0;
	}
}
