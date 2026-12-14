using data;
using java.io;
using java.util;
using kairo.unity.m3d4.util3d;
using kairo.unity.ui;
using main;

namespace game;

public class Map
{
	public AppData apdat_;

	private UserData udat_;

	public const int STEP_W = 60;

	public const int STEP_H = 30;

	public static int MAPCHIP_WNUM;

	public static int MAPCHIP_HNUM;

	public static int MAPCHIP_WNUM2;

	public static int MAPCHIP_HNUM2;

	public int[][] appearPoint_;

	private int[] screen_pos;

	private int[] camera_pos;

	public int[][] mapEva_;

	public int[][] mapEva_enemy;

	public byte[][] mapPlainValue_;

	public static int[][][] MAPCHIP_SPOS;

	public static Vector doorPosList;

	public static int[][][] TOWN_ADDRESS;

	public static int[][][] MONSTERAPPEAR_ADDRESS;

	public static int DISP_ENEMYAREA;

	public static int DISP_EVA;

	public static int DISP_BUILDAREA;

	public static readonly string[] LOAD_FILENAME;

	public static int loadFileIndex;

	private static readonly int[][] temp_off;

	internal int[] hit_rect;

	private static readonly int[] CONVERT_MRC;

	public int[][] mapEvaMini;

	public const int DE1 = 100;

	public const int DE2 = 50;

	public const int DE3 = 30;

	public const float DH1 = 0.8f;

	public const float DH2 = 0.9f;

	public const float DH3 = 0.95f;

	public static readonly int[] DEF_ADD_ENEMY;

	public static readonly int[] DEF_ADD_ENEMY_PYRAMID;

	public static readonly float[] DEF_MULTI_HUMAN;

	public static readonly float[] DEF_MULTI_HUMAN_INVERSION;

	internal int DEF_INIT;

	private static int[] cstg_spos;

	private static Vector3D cstg_gpos;

	public int[][] BACHARA_OFF;

	public static int[] DISP_RECT;

	private static int[][] DISP_RECT_SPOS;

	private static int[][] DISP_RECT_ADDRESS;

	public void Init()
	{
	}

	public static void CreateMap()
	{
	}

	public void LoadMap(byte[] source)
	{
	}

	public static void Load2()
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public void Draw(Graphics g)
	{
	}

	public void Draw_copyArea(Graphics g, int[] draw_rect)
	{
	}

	public void UpdateMapchipId()
	{
	}

	public bool InMap(int[] address)
	{
		return false;
	}

	public bool InMap(int xi, int yi)
	{
		return false;
	}

	public void Update_roadCompretion()
	{
	}

	public bool ChCommtonTenantData(int e_x, int e_y, int tenantDataId)
	{
		return false;
	}

	public static Vector3D GetGlobalPosFromAddress(int[] address, Vector3D global_pos)
	{
		return null;
	}

	public static Vector3D GetGlobalPosFromAddress(int xi, int yi, Vector3D global_pos)
	{
		return null;
	}

	public static Vector3D GetGlobalPosFromAddress2(int xi, int yi, Vector3D global_pos)
	{
		return null;
	}

	public void Cal_evaCoatMulti(int[][] data, int cx, int cy, float[] muliti_param, int[][] array)
	{
	}

	public void Cal_evaCoatAdd(int[][] data, int cx, int cy, int[] add_param, int[][] array)
	{
	}

	public void Update_mapEva()
	{
	}

	public static bool IsInTown(int xi, int yi)
	{
		return false;
	}

	public static bool IsInTownFence(int xi, int yi)
	{
		return false;
	}

	public static bool IsInMap(int xi, int yi)
	{
		return false;
	}

	public static Vector3D ChangeScreenToGlobal(int sx, int sy)
	{
		return null;
	}

	public int GetDirectToTown(int[] address)
	{
		return 0;
	}

	public void SpreadTown()
	{
	}

	public void SetNestTownExtend()
	{
	}

	public void SetTownExtend(int townAddressIndex)
	{
	}

	public void DrawBuildAnimeChara(Graphics g, int dx, int dy, int depth, Tenant tenant, TenantData tenantData, int frame, int[] address)
	{
	}

	public void SetDispRectAddress()
	{
	}
}
