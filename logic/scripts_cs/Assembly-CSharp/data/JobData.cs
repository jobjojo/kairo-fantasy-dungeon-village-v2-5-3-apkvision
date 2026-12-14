using game;
using java.io;
using java.util;
using main;

namespace data;

public class JobData : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	public string name_;

	public int older_;

	public int[] imgId_;

	public int genderType_;

	public int battleType_;

	public int presentType_;

	public int jobBonusType_;

	public int[] bp_xlsMax_;

	public int[] bp_xlsRate_;

	public int[] salary_;

	public int[] tenantUseDifficult_;

	public int jobChangeCost_;

	public int jobChangeMedalNum_;

	public int[] presentItemType_;

	public int masterBonusType_;

	public int masterBonusValue_;

	public int lvUpDifficult_;

	public int lvUpBPRoot_;

	public string jobBonusExplain_;

	public static JobData magicJobData;

	public static JobData adventureJobData;

	public const int CHARGETYPE_SLASH = 0;

	public const int CHARGETYPE_BOW = 1;

	public const int BATTLETYPE_NIGHT = 0;

	public const int BATTLETYPE_MAGIC = 1;

	public const int BATTLETYPE_MONK = 2;

	public const int BATTLETYPE_BOW = 3;

	public const int BATTLETYPE_KING = 4;

	public const int FLAG_INIT = 1;

	public const int FLAG_MAGIC = 2;

	public const int FLAG_ADVENTURE = 4;

	public const int FLAG_JB_MARCHANT = 8;

	public const int FLAG_JB_COCK = 16;

	public const int FLAG_JB_NIGHT = 32;

	public const int FLAG_JB_BOW = 64;

	public const int FLAG_JB_MAGIC = 128;

	public const int FLAG_JB_KING = 256;

	public const int GENDER_MAN = 0;

	public const int GENDER_WOMAN = 1;

	public const int GENDER_TYPE_COMMON = -1;

	public const int GENDER_TYPE_MAN = 0;

	public const int GENDER_TYPE_WOMAN = 1;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int JBTYPE_MARCHANT = 0;

	public const int JBTYPE_COCK = 1;

	public const int JBTYPE_NIGHT = 2;

	public const int JBTYPE_BOW = 3;

	public const int JBTYPE_MAGIC = 4;

	public const int JBTYPE_KING = 5;

	public const int JBTYPE_CLOWN = 6;

	public const int JBTYPE_MYHOME = 7;

	public const int JBTYPE_FARMER = 8;

	public const int JBTYPE_BUILDER = 9;

	public const int JBTYPE_MAX = 10;

	public static int[] jbTypeNum;

	public static Vector magicJob_;

	public JobData()
	{
	}

	public JobData(string src)
	{
	}

	public void Load(string src)
	{
	}

	public int GetImgId()
	{
		return 0;
	}

	public int GetImgId(CharacterData charaData)
	{
		return 0;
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

	public static void CalJobBonusTypeNum()
	{
	}
}
