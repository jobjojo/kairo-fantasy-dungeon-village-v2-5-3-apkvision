using game;
using java.util;
using kairo.unity.graphics;
using kairo.unity.m3d4.util3d;
using kairo.unity.surface;
using kairo.unity.ui;
using kairo.unity.util;

namespace form;

public class GameForm : MyFormBase
{
	private int errFunc_;

	private int errLine_;

	private UserData udat_;

	public const int STATE_MAIN = 0;

	public const int STATE_BUILD = 1;

	public const int STATE_USER = 2;

	public const int STATE_BACK = 3;

	public const int STATE_DUNGEON_SELECT = 4;

	public const int STATE_DUNGEON_MOVE = 5;

	public const int STATE_CHASE_CHARA = 6;

	public const int STATE_CHASE_TENANT = 7;

	public int state_;

	public int stateCnt_;

	public static readonly int[][] softLabels_;

	private new SubForm dialog_;

	private SubForm subForm_;

	private SubForm menu_;

	public int frame_;

	public Vector questList_;

	public int questIndex_;

	public int[] cameraMoveGoalSpos;

	public int manyAppearHumanCnt_;

	public int test_manyAppearHuman;

	public const int MANYAPPEARHUMAN_TIME = 500;

	public long proc_time;

	public long draw_time;

	public static int BOTTOM_INFO_BAR;

	public static int VIEW_X;

	public static int VIEW_Y;

	public static int VIEW_W;

	public static int VIEW_H;

	public const int SCR_EVENT = 0;

	public const int SCR_WAIT = 1;

	public const int SCR_SCENE = 2;

	public const int SCR_SPECIAL = 3;

	public Vector script_;

	public int offYear_;

	public int offMonth_;

	public int offHour_;

	public long offMoney_;

	public int offSeason_;

	public int scale_;

	public int pinchScaleValue_;

	public const int PINCH_SACLE_PADDING = 40;

	public static Offscreen offGameScreen_;

	private static bool resetOffscreen_;

	public bool buildTrackX_;

	public bool buildTrachY_;

	public bool isBuildTrack_;

	public int buildDownX_;

	public int buildDownY_;

	public bool buildLock_;

	public int touchBuildDragFrame_;

	public bool touchSkip_;

	private const int CURSOR_HIDE_WAIT = 40;

	private int cursorPressCnt_;

	private int cursorHideWait_;

	public bool autoSave_;

	public static int DISP_COPAREA;

	public static int[] MENU_BACK;

	public static int FLG_PROCESSTIME;

	public static int SHOW_FPS;

	public static int SHOW_MEMORY;

	public static int SHOW_ROUTETIME;

	public static int SHOW_PROCTIME;

	public static int SHOW_PDTIME;

	public static int SHOW_DRAWNUM;

	public static int SHOW_CHUUSER;

	public static int SHOW_DEBUGDRAW;

	public static int SHOW_DEBUGDRAW2;

	public static int SHOW_DEBUGDRAW3;

	public int LEAGUE_SCHEDULE_UPDATECNT;

	public const int LEAGUE_SCHEDULE_UPDATETIME = 12;

	public Vector3D buildTenant_gpos;

	public int[] buildTenant_cpos;

	public int[] buildCursor_pos;

	public int[] buildCursor_address;

	public static long pri_calTIme;

	public static long calTime;

	public bool addQuestFalse;

	public Vector charaList;

	public const int DLGID_TESTLIMIT = 105;

	public static int review_Frame_;

	public static int reviewStep_;

	public static int CHARA_PUTUP_BONUS_TEST;

	private long offscreenMoney_;

	private string offscreenMoneyString_;

	private int[] offUpdateSRect;

	private bool flg_allDraw;

	public string build_btmMessage;

	public int build_btmCnt;

	private static int[] chBuildAddress;

	private int[] getScaleRange_tmp;

	private static int[] touch_startDragPos;

	private static int[] touch_pos;

	private static int[] touch_posAddress;

	private static int[] touch_startDragSPosCenter;

	private long lastPinchTime_;

	public Vector3D touchCameraSpeed_;

	public Vector3D touchCameraDecimal_;

	public FastVector touchCameraPoint_;

	public bool touchDragCamera_;

	public bool touchBuildDrag_;

	public const int BBARTYPE_ICON = 0;

	public const int BBARTYPE_LEFT = 1;

	public const int BBARTYPE_RIGHT = 2;

	public static readonly int[] BBAR_ICON_DATA;

	public static readonly int[][] BBAR_LEFT_DATA;

	public static readonly int[][] BBAR_RIGHT_DATA;

	public static readonly int BBAR_LEFT_BASE_W;

	public static readonly int BBAR_RIGHT_BASE_W;

	public const int TBTYPE_ST = 0;

	public const int TBTYPE_ICON = 1;

	public const int TBTYPE_LEFT = 2;

	public const int TBTYPE_TIME = 3;

	public const int TBTYPE_LEFT2 = 4;

	public const int TBTYPE_RIGHT = 5;

	public const int TBTYPE_END = 6;

	public const int TBTYPE_MAX = 7;

	public static readonly int[][] TBDATA;

	public static readonly int[][] TBLEFT_DATA;

	public static readonly int[][] TBRIGHT_DATA;

	public const int TBDATA_SY = 0;

	public const int TBDATA_SH = 24;

	public static readonly int TBAR_RIGHT_BASE_W;

	public static readonly int TBAR_LEFT_BASE_W;

	public static readonly int[] TBDRAW_TYPE;

	public static readonly int[] OVERVALUEOFF_RATE;

	private int[] buildEffectAddress;

	public override string ToString()
	{
		return null;
	}

	public GameForm()
		: base(0)
	{
	}

	public override bool Init()
	{
		return false;
	}

	public void GameScreenLayout(out int width, out int height, out Image.Format format, out Image.Filter filterMode)
	{
		width = default;
		height = default;
		format = default;
		filterMode = default;
	}

	public bool StaticRender(Graphics g, Offscreen offscreen)
	{
		return false;
	}

	public bool RenderGameScreen(Graphics g, Offscreen offscreen)
	{
		return false;
	}

	public void ResetOffscreen()
	{
	}

	public void InitOffscreen()
	{
	}

	public int[] GetFirstScript()
	{
		return null;
	}

	public void ClearScript()
	{
	}

	public void AddCommandWait(int wait)
	{
	}

	public void AddCommandEvent(int evtId)
	{
	}

	public void AddCommandScene(int on)
	{
	}

	public void AddCommandSpecial(int[] arg)
	{
	}

	public void Script()
	{
	}

	public override bool Resume()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	public void ChangeState(int state)
	{
	}

	public override bool Update()
	{
		return false;
	}

	private bool _update(int frameCount)
	{
		return false;
	}

	public void UpdateOffscreenTopBar(Graphics g)
	{
	}

	public void UpdateOffscreen(Graphics g)
	{
	}

	public void SetAllDraw()
	{
	}

	public override void Draw(Graphics g)
	{
	}

	public void Draw_main(Graphics g)
	{
	}

	public void _draw(Graphics g)
	{
	}

	public void ProgressTime(int add, int frameCount)
	{
	}

	public void SetBuildBtmMessage(string str, int cnt)
	{
	}

	public int GetSeason(int month)
	{
		return 0;
	}

	public void Start_chProcTime()
	{
	}

	public void End_chProcTime()
	{
	}

	public void StartDungeonStart(int startIndex)
	{
	}

	public void StartManyAppearHuman()
	{
	}

	public bool IsInDrawScreen(int left, int top, int w, int h)
	{
		return false;
	}

	public bool ChBuild(int ax, int ay)
	{
		return false;
	}

	public bool ChBuild(int ax, int ay, int tenantBuildMode, bool updateHelpMsg)
	{
		return false;
	}

	public bool ChBuild(int[] address, int tenantBuildMode, bool updateHelpMsg)
	{
		return false;
	}

	public void ProcBuild(int[] address, int inversion)
	{
	}

	public void UpdateBuildableData()
	{
	}

	public void UpdateEnemyAppearData()
	{
	}

	public void AddQuest()
	{
	}

	public int GetGameWidth()
	{
		return 0;
	}

	public int GetGameHeight()
	{
		return 0;
	}

	private int[] GetScaleRange()
	{
		return null;
	}

	private int GetScaleMin()
	{
		return 0;
	}

	private int GetScaleMax()
	{
		return 0;
	}

	private void SetScale(int scale)
	{
	}

	public override int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}

	public void OnTouchCamera(int type, int v, TouchEvent e)
	{
	}

	public void SetCameraPosition(int x, int y)
	{
	}

	public void SetCursorPosition(int x, int y)
	{
	}

	public void Draw_btmBarParts(Graphics g, int type, int dx, int dy, int w)
	{
	}

	public void Draw_topBarParts(Graphics g, int posType, int drawType, int dx, int dy)
	{
	}

	public void Draw_topBarParts2(Graphics g, int type, int dx, int dy, int w)
	{
	}

	public int Get_drawTopBarPartsOx(int type)
	{
		return 0;
	}

	public static void Draw_dungeonInfo(Graphics g, Quest quest, int mode)
	{
	}

	private void Draw_buildObj(Graphics g)
	{
	}

	public void Draw_buildSelectEffect(Graphics g, int xi, int yi)
	{
	}

	public bool IsTopFormMain()
	{
		return false;
	}

	public void Draw_rightTopInfo(Graphics g, int x, int y)
	{
	}

	public override bool ProcessBackKey()
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
