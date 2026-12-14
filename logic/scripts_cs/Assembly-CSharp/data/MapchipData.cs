using game;
using kairo.unity.ui;
using main;

namespace data;

public class MapchipData : BaseData
{
	public static AppData apdat_;

	public static UserData udat_;

	public string name_;

	public int img_;

	public int seb_;

	public int depth_;

	public int tenantDataId_;

	public const int FLAG_GROUND = 1;

	public const int FLAG_SKY = 2;

	public static MapchipData skyMapchipData;

	public MapchipData()
	{
	}

	public MapchipData(string src)
	{
	}

	public void Load(string src)
	{
	}

	public static void DrawMapchip(Graphics g, int dx, int dy, int mapchipId, int inversion)
	{
	}

	public static void DrawMapchip2(Graphics g, int cx, int cy, int mapchipId, int inversion)
	{
	}
}
