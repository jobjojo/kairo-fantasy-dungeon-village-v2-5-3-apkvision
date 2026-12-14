using System;
using java.lang;
using kairo.unity.ui;

namespace form;

public class BootForm : MyFormBase, JRunnable
{
	private const int WAIT = 4;

	private int frame_;

	private int loop_;

	private int bowWait_;

	private int loadMax_;

	private int loadCnt_;

	private int frame_wait;

	private int frame_main;

	private byte[] regist_;

	private new SubForm dialog_;

	private string error_;

	private JThread th_;

	private Exception e_;

	private const int RESLOAD_IMG_CHARA = 2;

	private const int RESLOAD_SEB_CHARA00 = 0;

	private const int RESLOAD_SEB_CHARA01 = 1;

	private const int RESLOAD_SEB_CHARA02 = 2;

	private const int RESLOAD_SEB_CHARA03 = 3;

	private const int RESLOAD_SEB_LOGO = 4;

	private const int RESLOAD_SEB_WEAPON = 5;

	private ResourceManager resLoad_;

	private const int STATE_BOOT = 0;

	private const int STATE_LOAD = 1;

	private const int STATE_REGIST = 2;

	private const int STATE_ERROR = 3;

	private const int STATE_FINISH = 4;

	private const int STATE_VERSIONUP = 5;

	private int state_;

	private static readonly int[][] softLabels_;

	private int anime_mode;

	private int anime_ballY;

	private int anime_cnt;

	private const int ANIME_LEFT_X = 66;

	private const int ANIME_RIGHT_X = 174;

	private const int ANIME_ONEWAY_TIME = 20;

	private const int ANIME_KICK_TIME = 5;

	public override string ToString()
	{
		return null;
	}

	public BootForm()
		: base(0)
	{
	}

	public override bool Init()
	{
		return false;
	}

	private void Init2()
	{
	}

	public override bool Update()
	{
		return false;
	}

	public void SmartBeginPaint(Graphics g)
	{
	}

	public override void Draw(Graphics g)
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

	public void LoadBox(Graphics g, string str, int cnt, int num)
	{
	}

	private void ChangeState(int state)
	{
	}

	private void InitApp()
	{
	}

	public void Run()
	{
	}

	public void Download()
	{
	}

	public void Load()
	{
	}

	public void UpdateScoreFromNetwork()
	{
	}

	public byte[][] DivServerData(string url)
	{
		return null;
	}

	public override int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool ProcessBackKey()
	{
		return false;
	}
}
