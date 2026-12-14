using game;
using java.io;
using main;

namespace data;

public class PopularBonus : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	public string name_;

	public int termValue_;

	public int charaDataId_;

	public int asEventDataId_;

	public int[][] execsScript_;

	public const int FLAG_INIT = 1;

	public const int FLAG_CHARA = 2;

	public const int FLAG_ASEVENT = 4;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public PopularBonus()
	{
	}

	public PopularBonus(string src)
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
}
