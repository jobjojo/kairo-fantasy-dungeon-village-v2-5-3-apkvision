using java.io;
using java.util;
using kairo.unity.m3d4.util3d;
using kairo.unity.ui;
using main;

namespace game;

public class Camera
{
	public AppData apdat_;

	public Canvas canvas_;

	public UserData udat_;

	private static Camera instance;

	public int state_;

	public Character2 subPlayer_;

	public Character2 subMonster_;

	public Tenant subTenant_;

	public Quest subQuest_;

	public Character2 old_subPlayer_;

	public Character2 old_subMonster_;

	public Tenant old_subTenant_;

	public Quest old_subQuest_;

	public static bool CAMERA_LIMIT;

	public const int CAMERA_MODE_FREE = 0;

	public const int CAMERA_MODE_BALL = 1;

	public const int CAMERA_MODE_AUTO = 2;

	public int mode_;

	public static Vector3D pos;

	public static Vector3D old_pos;

	public static Vector3D cursor_pos;

	public static int[] camera_spos;

	public static int[] camera_cpos;

	public static Vector3D camera_gpos;

	public static int[] camera_address;

	public static Vector3D camera_goalGPos;

	public static int[] camera_gopos;

	public Vector3D v;

	public Vector3D a;

	public int[][] cameraLimitSPos;

	public const float MAP_STEP_GW = 100f;

	public const float MAP_STEP_GH = 100f;

	public const int MAP_STEP_SW = 60;

	public const int MAP_STEP_SH = 30;

	public static int[] MAP_SCREEN_BASE_POS;

	public int cursorCnt_;

	public int subCursorCnt_;

	public const int CURSOR_MAX = 80;

	public const int SUBCURSOR_MAX = 100;

	private int[] CURSOR_LIMIT_OFF;

	internal long lastKeyTime_;

	internal long diffKeyTime_;

	public float cursorAccel_;

	public int cnt_autoFocus;

	public int TIME_AUTOFOCUS;

	public Vector3D limit_pos_lt;

	public Vector3D limit_pos_rb;

	public Vector3D limit_pos_base;

	public static int CAMERA_R_W;

	public static int FLG_DISPHITRECT;

	public static float CONVERT_SG_A;

	public static float CONVERT_SG_B;

	public static float CONVERT_SG_C;

	public static float CONVERT_SG_D;

	public static Vector3D ch_global_pos;

	public static int[] ch_screen_pos;

	public static float UPX_FROMX;

	public static float UPX_FROMZ;

	public static float UPZ_FROMX;

	public static float UPZ_FROMZ;

	public static float OFF_SX;

	public static float OFF_SY;

	public static int DRAW_CENTER_X;

	public static int DRAW_CENTER_Y;

	public static int DRAW_VIEW_X;

	public static int DRAW_VIEW_Y;

	public static int DRAW_VIEW_W;

	public static int DRAW_VIEW_H;

	public const int STATE_NORMAL = 0;

	public const int STATE_CHASE = 1;

	public const int STATE_MOVE = 2;

	public Vector3D CAMERA_BASE_GPOS;

	public Vector3D CAMERA_ADS_GPOS;

	public Vector3D[] chPos;

	public Vector3D camera_pos1;

	public int[] temp_spos;

	public bool flg_disp;

	public static bool touchCursorRevision_;

	public const int INFO_FRAME_MAX = 50;

	public int infoFrame_;

	private static int[] temp_cstg;

	private static Vector3D temp_csta;

	private static int[] cgtc_spos;

	private static int[] KEY_MOVE_TW;

	private static int[] KEY_MOVE_NW;

	public int cursorPressCnt_;

	internal int[][] CAMERA_RECT;

	private static int[] temp_cursorSPos;

	private static int[] temp_cpos;

	private static Vector hitList;

	public static Camera GetInstance()
	{
		return null;
	}

	private Camera()
	{
	}

	public void Init()
	{
	}

	public void ChangeState(int state)
	{
	}

	public void Update_pos()
	{
	}

	public void Draw_cameraPos(Graphics g)
	{
	}

	public static void ConvertScreenToCamera(Vector3D screen_pos, Vector3D camera_pos)
	{
	}

	public static void ConvertScreenToCamera(Vector3D screen_pos, int[] camera_pos)
	{
	}

	public static void ConvertScreenToCamera(int sx, int sy, int[] camera_pos)
	{
	}

	public static void ConvertScreenToCamera(int[] screen_pos, int[] camera_pos)
	{
	}

	public static void ConvertGlobalToScreen(Vector3D global_pos, Vector3D screen_pos)
	{
	}

	public static void ConvertGlobalToScreen(Vector3D global_pos, int[] screen_pos)
	{
	}

	public static void ConvertScreenToGlobal(int[] screen_pos, Vector3D global_pos)
	{
	}

	public static void ConvertScreenToGlobal(Vector3D screen_pos, Vector3D global_pos)
	{
	}

	public static void ConvertAddressToScreen(int[] address, int[] screen_pos)
	{
	}

	public static void ConvertAddressToGlobal(int[] address, Vector3D global_pos)
	{
	}

	public static void ConvertAddress2ToGlobal(int[] address, Vector3D global_pos)
	{
	}

	public static void ConvertAddress2ToGlobal(int xi, int yi, Vector3D global_pos)
	{
	}

	public static void ConvertScreenToAddress(int[] screen_pos, int[] address)
	{
	}

	public static void ConvertScreenToAddress(Vector3D screen_pos, int[] address)
	{
	}

	public static void ConvertGlobalToAddress(Vector3D global_pos, int[] address)
	{
	}

	public static void ConvertGlobalToAddress2(Vector3D global_pos, int[] address)
	{
	}

	public static void ConvertGlobalToCamera(Vector3D global_pos, int[] camera_pos)
	{
	}

	public void Update_normal()
	{
	}

	public void SetDungeonPos(Tenant dungeon)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public void SetCameraRect()
	{
	}

	public static void SetDrawCenter(int viewX, int viewY, int viewW, int viewH)
	{
	}

	public void DrawCursor(Graphics g)
	{
	}

	public void Collision(int cursor_sx, int cursor_sy)
	{
	}
}
