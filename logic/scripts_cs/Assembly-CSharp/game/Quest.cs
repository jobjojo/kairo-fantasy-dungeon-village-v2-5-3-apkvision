using data;
using java.io;
using kairo.unity.ui;
using main;

namespace game;

public class Quest
{
	public AppData apdat_;

	private UserData udat_;

	public int uid_;

	public int dataId_;

	public int treasureLv_;

	public int[] address_;

	public Tenant dungeon_;

	public MAA maa_;

	public int state_;

	public int stateCnt_;

	public bool new_;

	public int loadData_dungeon_;

	public int loadData_maa_;

	public const int STATE_NORMAL = 0;

	public const int LOOT_MONEY = 0;

	public const int LOOT_ITEM = 1;

	public const int LOOT_WEAPON = 2;

	public const int LOOT_ARMOUR = 3;

	public const int LOOT_ACCESSORY = 4;

	private static int[] camera_pos;

	public static int QUEST_UID;

	public void Init()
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

	public void Draw(Graphics g)
	{
	}

	public void ChangeState(int nextState)
	{
	}

	public static Quest GenerateQuest(QuestData guestData, int[] address)
	{
		return null;
	}

	public void SetDungeonData(Tenant dungeon)
	{
	}

	public static int GetUniqueId()
	{
		return 0;
	}

	public void SetDungeon(Tenant dungeon)
	{
	}

	public Tenant GetDungeon()
	{
		return null;
	}

	public static int[] GetQuestAppearAddress()
	{
		return null;
	}

	public static bool GetQuestAppearAddress2(int[] address)
	{
		return false;
	}

	public static void EndSelectQuest()
	{
	}

	public static void ClearQuest(QuestData questData)
	{
	}

	public QuestData GetQuestData()
	{
		return null;
	}
}
