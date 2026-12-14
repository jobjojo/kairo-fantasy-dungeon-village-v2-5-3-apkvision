using game;
using java.io;
using main;

namespace data;

public class ArmourData : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	public string name_;

	public int type_;

	public int icon_;

	public int rankQuest_;

	public int price_;

	public int[] eq_param_;

	public int presentType_;

	public int older_;

	public int haveNum_;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int FLAG_INIT = 1;

	public const int FLAG_QUEST = 2;

	public const int TYPE_HEAD = 0;

	public const int TYPE_SHIELD = 1;

	public const int TYPE_ARMOUR = 2;

	public ArmourData()
	{
	}

	public ArmourData(string src)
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

	public int GetPresentPrice()
	{
		return 0;
	}
}
