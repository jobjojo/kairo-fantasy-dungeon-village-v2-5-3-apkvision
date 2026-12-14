using data;
using kairo.unity.ui;
using main;

namespace game;

public class Mapchip
{
	public AppData apdat_;

	private UserData udat_;

	private Tenant tenant_;

	public int tenantDataId_;

	public bool is4Ground_;

	public bool is4GroundEntrance_;

	public int state_;

	public int stateCnt_;

	public int routeState_;

	public int mapchipDataId_;

	public int mapchipFrame_;

	public int mapchipInversion_;

	public int mapchipRoadCompretion_;

	public int mapchipFence_;

	public int mapchipDoor_;

	public int[] address_;

	public int flag_;

	public const int FLG_BUILDABLE = 1;

	public const int FLG_ENEMYAREA = 2;

	public const int STATE_TENANT = 1;

	public const int STATE_MAPCHIPOBJ = 2;

	public const int STATE_ROAD = 3;

	public const int STATE_PLAIN = 4;

	public const int STATE_FENCE = 5;

	public const int STATE_ENTRANCE1 = 6;

	public const int STATE_ENTRANCE2 = 7;

	public const int STATE_DUNGEON = 8;

	public const int STATE_GIMMICK = 9;

	public const int STATE_ITEMCOLLECT = 10;

	public const int STATE_SEA = 11;

	public const int STATE_BACKOBJ = 12;

	public const int ROUTESTATE_NOTPASS = 0;

	public const int ROUTESTATE_ROAD = 1;

	public const int ROUTESTATE_PLAIN = 2;

	public const int ROUTESTATE_NOTIN = 3;

	public const int ROUTESTATE_PASS = 4;

	public static readonly bool[][] CH_ROUTE;

	public bool done;

	public int cost;

	public Mapchip from;

	public static int[][] FENCE_OFF;

	public static int[] FENCE_FRAME;

	public static int[][] DOOR_OFF;

	public Mapchip()
	{
	}

	public Mapchip(int xi, int yi)
	{
	}

	public void Init()
	{
	}

	public void Draw(Graphics g, bool offscreen)
	{
	}

	public void ChangeState(int nextState)
	{
	}

	public void BuildTenant(Tenant tenant, int tenantDataId, int mapchipFrame)
	{
	}

	public void BuildRoad(int tenantDataId)
	{
	}

	public void BuildBackObj(int tenantDataId)
	{
	}

	public void DestructTenant(bool effect)
	{
	}

	public void DestructRoad()
	{
	}

	public TenantData GetTenantData()
	{
		return null;
	}

	public TenantData GetTenantData(int specifyState)
	{
		return null;
	}

	public void SetTenant(Tenant tenant)
	{
	}

	public Tenant GetTenant()
	{
		return null;
	}

	public void SetFecnceData(int fenceId)
	{
	}

	public void SetDoorData(int doorId)
	{
	}
}
