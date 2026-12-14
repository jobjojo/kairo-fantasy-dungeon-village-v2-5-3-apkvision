using game;
using java.io;
using main;

namespace data;

public class MagicPotRecipe : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	public string name_;

	public int objType_;

	public int objDataId_;

	public int[] mpotParam_;

	public int mpotKnowLedge_;

	public const int FLAG_INIT = 1;

	public const int FLAG_RECIPE = 2;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int TYPE_ITEM = 0;

	public const int TYPE_WEAPON = 1;

	public const int TYPE_ARMOUR = 2;

	public const int TYPE_ACCESSORY = 3;

	public const int TYPE_TENANT = 4;

	public MagicPotRecipe()
	{
	}

	public MagicPotRecipe(string src)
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
