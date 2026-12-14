using game;
using java.io;
using main;

namespace data;

public class AsEventData : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	public string name_;

	public int icon_;

	public int type_;

	public int efType_;

	public int efDetail_;

	public int price_;

	public int efValue_;

	public int townRank_;

	public string explain_;

	public string explain2_;

	public int actNum_;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int STATE_FINISH = 2;

	public const int FLAG_INIT = 1;

	public const int FLAG_ONCE = 2;

	public const int FLAG_ACT = 4;

	public const int FLAG_ACTASEVENT = 8;

	public const int EFTYPE_NICONICO = 0;

	public const int EFTYPE_PARAM = 1;

	public const int EFTYPE_REPUTAION = 2;

	public const int EFTYPE_EXTEND = 3;

	public const int EFTYPE_FESTIVAL = 4;

	public const int EFTYPE_MPOT_EXTEND = 5;

	public const int EFTYPE_MPOT_INTRODUCE = 6;

	public AsEventData()
	{
	}

	public AsEventData(string src)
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

	public void SetAsEventParam(CharacterData charaData)
	{
	}
}
