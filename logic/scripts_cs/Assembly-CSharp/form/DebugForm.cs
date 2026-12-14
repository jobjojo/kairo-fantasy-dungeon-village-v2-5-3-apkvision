using game;
using kairo.unity.m3d4.util3d;
using kairo.unity.ui;

namespace form;

public class DebugForm : MyFormBase
{
	private UserData udat_;

	private const int MODE_PARAM = 0;

	private const int MODE_GAMEPARAM = 1;

	private const int MODE_WINDOW = 2;

	public int mode;

	public int state_;

	public int select_;

	public int frame_;

	public int ch_bgmIndex;

	public int ch_seIndex;

	public int ch_bgmVolumeIndex;

	public int ch_seVolumeIndex;

	public int[] ch_kickSound;

	public int[] ch_shootSound;

	public int human_job;

	public int human_weaponIndex;

	public int human_direct;

	public int human_seb;

	public int human_animeIndex;

	public int weapon_inside;

	public int weapon_anime;

	public int monster_dataId;

	public int monster_direct;

	public int monster_seb;

	public int monster_animeIndex;

	public int monster_anime;

	public static int fenceSebIndex;

	public static int doorFrameIndex;

	public static int flg_objReset;

	public static int humanDataIndex;

	public static int monsterDataIndex;

	public int efMagicIndex;

	public int ef_index;

	public int maIndex;

	public static int resource_tenant;

	public static int appear_dungeon;

	public static int appear_manyMonster;

	public static int appear_humanMany;

	public static int resource_charaData;

	public static int resource_equip;

	public static int resource_item;

	public static int resource_asEvent;

	public static int resource_mPotRecipe;

	public static int resource_job;

	public static int resource_monster;

	public static int all_chara_niconicoMax;

	public static int all_chara_putUpMax;

	public static int all_tenantLvMax;

	public static int all_mpotParamMax;

	public static int all_item10;

	public static int menu_open;

	public static int all_myhome;

	public static int w_charaMyHomeBonus;

	public static int w_monsterAppear;

	public static int w_asevent;

	public static int w_monster;

	public static int w_townPopularBonus;

	public static int w_questContinue;

	public static int w_tenantStrenBonus;

	public static int chW_itemGet;

	public static int testCharaEva;

	public static int testCharaJobAllMax;

	public static int testCharaAll9999;

	public static int testMonsterEva;

	public int TEST_P1_TEAM;

	public int TEST_P1_POTENTIAL;

	public int TEST_P1_FORMATION;

	public int TEST_P2_TEAM;

	public int TEST_P2_POTENTIAL;

	public int TEST_P2_FORMATION;

	public int TEST_STADIUM;

	public int TEST_GROUND;

	public static int TEST_STATE;

	public int ch_formationId;

	public int ch_ameftoId;

	public int ch_sChangeId;

	public static int max_fan;

	public static int max_assist;

	public static int max_nameValue;

	public static int flg_playerAll;

	public static int flg_playerLvMax;

	public static int flg_playerTPMax;

	public static int flg_formationMax;

	public static int flg_warPMax;

	public static int flg_researchPointMax;

	public static int flg_loadCheck;

	public static int flg_menuOpen;

	public static int flg_leagueMax;

	public static int flg_qmMax;

	public static int flg_trainingMax;

	public static int flg_fanPMax;

	public static int flg_tradeMax;

	public static int flg_tenantMax;

	public static int flg_sponsorMax;

	public static int flg_svisorMax;

	public static int flg_LVMAX_svisor;

	public static int flg_LVMAX_fanAct;

	public static int flg_LVMAX_sponsor;

	public static int flg_LVMAX_tenant;

	public static int tpp_index;

	public int tpp_scrollValue_;

	public const int TPP_DISPMAX = 13;

	public static int chFanBonusIndex;

	public static int ch_news;

	public static int ch_talks;

	public static int ch_eventMsgs;

	public static int ch_elements;

	public static int ch_popUp;

	public static int ch_questData;

	private int fukiIndex_;

	private int fukiFrame_;

	private int trophyIndex_;

	internal string[] on_off;

	internal string[] str_direct;

	internal string[] waku;

	internal string[] str_inside;

	internal string[] gender_name;

	private Vector3D[] chM_pos_x;

	private int[][] chM_moveData_x;

	private Vector3D[] chM_pos_z;

	private int[][] chM_moveData_z;

	public string[] tppStr;

	public DebugForm()
		: base(0)
	{
	}

	public override bool Init()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	public override bool Update()
	{
		return false;
	}

	public bool Update_param()
	{
		return false;
	}

	public bool Update_gameParam()
	{
		return false;
	}

	public bool Update_window()
	{
		return false;
	}

	public override void Draw(Graphics g)
	{
	}

	public void Draw_param(Graphics g)
	{
	}

	public void Draw_gameParam(Graphics g)
	{
	}

	public void Draw_window(Graphics g)
	{
	}

	public override bool Resume()
	{
		return false;
	}

	public void Draw_charaAndWeapon(Graphics g)
	{
	}

	public void Draw_monster(Graphics g)
	{
	}

	public void Draw_fenceAndPlain(Graphics g)
	{
	}

	public void Draw_doorAndPlain(Graphics g)
	{
	}

	public void Proc_effect(int efIndex)
	{
	}

	public void Draw_evaMap(Graphics g, int mode)
	{
	}

	public void SetChMoveData(Graphics g, float speed)
	{
	}

	public string[] GetTPPStr()
	{
		return null;
	}

	public void OpenGameElement()
	{
	}
}
