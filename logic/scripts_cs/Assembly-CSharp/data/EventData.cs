namespace data;

public class EventData : BaseData
{
	public const int TYPE_SYSTEM = 0;

	public const int TERM_NG = 0;

	public const int TERM_MONEY = 1;

	public const int TERM_EVENT = 2;

	public const int TERM_YEAR = 3;

	public const int TERM_MONTH = 4;

	public const int TERM_WEEK = 5;

	public const int TERM_HOUR = 6;

	public const int TERM_RANK = 7;

	public const int TERM_NUM_MATCH = 8;

	public const int TERM_NUM_WIN = 9;

	public const int TERM_NUM_DRAW = 10;

	public const int TERM_NUM_LOSE = 11;

	public const int TERM_NUM_FAN = 12;

	public const int SCR_MONEY = 0;

	public const int SCR_EVENT = 1;

	public const int SCR_TALK = 2;

	public const int SCR_TALK_CHARA = 3;

	public const int SCR_NEWS = 4;

	public const int SCR_EVTMSG = 5;

	public const int SCR_DELAY = 6;

	public const int SCR_WAIT = 7;

	public const int SCR_FLAG_ON = 8;

	public const int SCR_FLAG_OFF = 9;

	public const int SCR_DUNGEON_SELECT = 10;

	public const int SCR_BOSS_APPEAR = 11;

	public const int SCR_FIRST_CHARA = 12;

	public const int SCR_FIRST_MAA = 13;

	public const int SCR_FIRST_DUNGEON = 14;

	public const int SCR_MEALCENEMONY = 15;

	public const int SCR_RANKUP = 16;

	public const int SCR_ASEVENT_GENERIC = 17;

	public const int SCR_ALL_NICONICO_UP = 18;

	public const int SCR_ADVERTISE = 19;

	public const int SCR_TENANT = 20;

	public const int SCR_CHARA = 21;

	public const int SCR_TOWNPOPULAR_STOCK = 22;

	public const int SCR_TOWNPOPULAR = 23;

	public const int SCR_THANKS_TENANT = 24;

	public const int SCR_THANKS_WEAPON = 25;

	public const int SCR_THANKS_ARMOUR = 26;

	public const int SCR_THANKS_ACCESSORY = 27;

	public const int SCR_THANKS_ITEM = 28;

	public const int SCR_MEDAL = 29;

	public const int SCR_GET_TENANTMOVE = 30;

	public const int SCR_GET_JOB_AWARD = 31;

	public const int SCR_GET_MEDAL_AWARD = 32;

	public const int SCR_GET_ASEVENT_AWARD = 33;

	public const int SCR_GET_TENANT_AWARD = 34;

	public const int SCR_TP_LOCKOFF = 35;

	public const int SCR_ADD_SHOP = 36;

	public const int SCR_TAX_INCOME = 37;

	public const int SCR_GET_MONEY_AWARD = 38;

	public const int SCR_GET_TPOINT_AWARD = 39;

	public const int SCR_TENANT_BONUS = 40;

	public string name_;

	public int type_;

	public int[][] termsScript_;

	public int[][] execsScript_;

	public static string[] stringTable_;

	public EventData()
	{
	}

	public EventData(string src)
	{
	}

	public void Load(string src)
	{
	}

	public static int[][] ReadScript(string source)
	{
		return null;
	}

	public static bool CheckScript(int[][] script, int scrId)
	{
		return false;
	}

	public static int Search(EventData[] events, int id)
	{
		return 0;
	}

	public static void LoadStringTable(string src)
	{
	}
}
