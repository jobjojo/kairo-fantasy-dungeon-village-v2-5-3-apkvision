using game;
using java.io;
using java.util;
using main;

namespace data;

public class QuestData : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	private string name_;

	public string nameDiscover_;

	public int type_;

	public int dungeonSearchBack_;

	public int appearRank_;

	public int cost_;

	public int[] dungeon_tenantData_;

	public int[] dungeon_treasureNum_;

	public int[] monster_zakoData_;

	public int monster_bossData_;

	private int monster_num_;

	public int[][] execsScript_;

	public int upTownPopular_;

	public int evaQuest_;

	public int clearNum_;

	public const int FLAG_INIT = 1;

	public const int FLAG_QUEST_BOSS = 2;

	public const int FLAG_QUEST_MANYMONSTER = 4;

	public const int FLAG_QUEST_RARE_DUNGEON = 8;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int TYPE_DUNGEON = 0;

	public const int TYPE_MONSTER = 1;

	public const int TREASURELV_MIN = 1;

	public const int TREASURELV_MAX = 9;

	public const int JOIN_MIN = 3;

	public const int JOIN_MAX = 9;

	public const int JOIN_ADD = -1;

	public static Vector BOSS_QUESTS;

	public static int CH_MODE;

	public static int CH_INDEX;

	public static Vector MANYMONSTER_QUESTS;

	public QuestData()
	{
	}

	public QuestData(string src)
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

	public string GetName()
	{
		return null;
	}

	public string GetName(bool isClear)
	{
		return null;
	}

	public int GetMonsterNum()
	{
		return 0;
	}
}
