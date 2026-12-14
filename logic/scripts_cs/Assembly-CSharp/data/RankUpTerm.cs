using game;
using java.io;
using main;

namespace data;

public class RankUpTerm : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	public string name_;

	public int[] terms_;

	public int[] termValues_;

	public const int FLAG_INIT = 1;

	public const int RANK_MIN = 0;

	public const int RANK_MAX = 5;

	public const int TERMTYPE_MONTHSELL = 0;

	public const int TERMTYPE_TENANTNUM = 1;

	public const int TERMTYPE_CHARANUM = 2;

	public const int TERMTYPE_TENANT = 3;

	public const int TERMTYPE_QUESTCLEAR = 4;

	public const int TERMTYPE_TOWNPOPULAR = 5;

	public const int TERMTYPE_ASEVENTNUM = 6;

	public const int TERMTYPE_MAX = 7;

	public static readonly string[][] TERM_NAME;

	public static readonly int[][] TERM_NUM_SEB;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public static int[] TERM_VALUE;

	public static bool[] rankUpTerm_ch;

	public static int[] rankUpTerm_value;

	public RankUpTerm()
	{
	}

	public RankUpTerm(string src)
	{
	}

	public void Load(string src)
	{
	}

	public static bool ChRankUpTerm(int nowRank)
	{
		return false;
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

	public static void UpRank(bool yorokobi)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
