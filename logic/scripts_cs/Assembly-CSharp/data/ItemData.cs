using game;
using java.io;
using kairo.unity.ui;
using main;

namespace data;

public class ItemData : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	public string name_;

	public int type1_;

	public int type2_;

	public int type3_;

	public int icon_;

	public int magicIndex_;

	public int rankShop_;

	public int rankQuest_;

	public int[] tenantItemUp_;

	public int[] mpotValue_;

	public int presentValue_;

	public int init_haveNum_;

	public int init_restNum_;

	public int price_;

	public int stockMax_;

	public int recoverValue_;

	public int older_;

	public string explain_;

	public int haveNum_;

	public int restNum_;

	public bool isShopSee;

	public const int FLAG_INIT = 1;

	public const int FLAG_QUEST = 2;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int PRESENTTYPE_HP = 0;

	public const int PRESENTTYPE_CHARGE = 1;

	public const int PRESENTTYPE_DEX = 2;

	public const int PRESENTTYPE_DEFFENCE = 3;

	public const int PRESENTTYPE_MAGIC = 4;

	public const int PRESENTTYPE_LUCK = 5;

	public const int PRESENTTYPE_MONEY = 6;

	public const int PRESENTTYPE_MPOT = 7;

	public const int PRESENTTYPE_RECOVER = 8;

	public const int PRESENTTYPE_MAGICLEARN = 9;

	public static readonly int[] ITEMBACK_ROOT;

	public static readonly int[] ITEMBACK_INDEX;

	public static readonly string[] MAGIC_NAME;

	public ItemData()
	{
	}

	public ItemData(string src)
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

	public void AddItem()
	{
	}

	public void AddItem(int num)
	{
	}

	public void SubItem()
	{
	}

	public static void Draw_itemExplain(Graphics g, ItemData itemData, int dx, int dy)
	{
	}
}
