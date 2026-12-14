using data;
using java.io;
using java.util;
using kairo.unity.ui;
using main;

namespace game;

public class MAA
{
	public AppData apdat_;

	private UserData udat_;

	public int uid_;

	public int[] address_;

	public int appearNumSum_;

	public int appearNumMax_;

	public int getExpSum_;

	public int maType_;

	public Character2 boss_;

	public int monsterArmyDataId_;

	public MAAGroup maaGroup_;

	public Vector monsterList_;

	public int state_;

	public int stateCnt_;

	public int withdrawalCnt_;

	public int appearNum_;

	public int aroundHumanNum_;

	public int[][] mapEva_human_base;

	public int[][] mapEva_human_chara;

	public int[][] mapEva_monster_base;

	public int[][] mapEva_monster_chara;

	public int loadData_boss_;

	public const int STATE_NORMAL = 0;

	public const int STATE_DISAPPEAR = 1;

	public const int STATE_BOSS = 2;

	public const int STATE_QUEST = 3;

	public const int DISAPPEAR_TIME = 100;

	public const int MAA_APPEAR_W = 3;

	public const int MAA_GENERATE_W = 4;

	public const int MATYPE_NORMAL = 0;

	public const int MATYPE_BOSS = 1;

	public const int MATYPE_QUEST = 2;

	public const int WITHDRAWAL_TIME = 600;

	public int temp_disAddress;

	public static int ILOVEFIGHTMAN;

	private static Vector walkAreaList;

	private static Vector getExpCharaList;

	public static readonly int[] APPEAR_NUM;

	public static readonly int[] APPEAR_NUM_AFTER5YEAR;

	public static int GMAB_ERROR_LINE;

	public static string[] GMAB_ERROR_STR;

	public static int MAA_UID;

	public void Init()
	{
	}

	public void ChangeState(int nextState)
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

	public bool Update()
	{
		return false;
	}

	public bool IsAppearMonster()
	{
		return false;
	}

	public bool IsAppearMonster2()
	{
		return false;
	}

	public int GetAppearRate()
	{
		return 0;
	}

	public Character2 AppearMonster(int[] appear_address, bool sizeCheck, int characterDataId)
	{
		return null;
	}

	public void Draw(Graphics g)
	{
	}

	public void Draw_afterZSort(Graphics g)
	{
	}

	public static MAA GenerateMonsterAppearBox(int maType, int[] appear_address, Character2 boss)
	{
		return null;
	}

	public static int GetUniqueId()
	{
		return 0;
	}

	public static void AddMyExp(Character2 monster)
	{
	}

	public static void GenerateMAAGroupFromChara(MAA maa, Character2 charger, Character2 target)
	{
	}

	public void Proc_monsterAppear()
	{
	}

	public void Proc_monsterAppear2(QuestData questData)
	{
	}

	public static void AppearMonsterFromHuman(Character2 chara)
	{
	}

	public void Dissolution()
	{
	}
}
