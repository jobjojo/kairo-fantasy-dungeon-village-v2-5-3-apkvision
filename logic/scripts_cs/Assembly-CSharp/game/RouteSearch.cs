using java.util;
using kairo.unity.ui;
using main;

namespace game;

public class RouteSearch
{
	public AppData apdat_;

	public Canvas canvas_;

	public static RouteSearch instance;

	public static long proc_time1;

	public static long proc_time2;

	public static long cal_procTime;

	public const bool DEBUG_ROUTESEARCH_LOG = false;

	public Vector nodeList;

	public const int ROUTECOST_ROAD = 5;

	public const int ROUTECOST_ROAD_NANAME = 7;

	public const int ROUTECOST_PLAIN = 50;

	public const int ROUTECOST_PLAIN_NANAME = 70;

	private Vector vec_moveMapchip;

	public static int error_line;

	public static int loop_cnt;

	public static RouteSearch GetInstance()
	{
		return null;
	}

	public void ClearNodeData()
	{
	}

	public void Search_main(int limitCost)
	{
	}

	public Mapchip GetMinNode()
	{
		return null;
	}

	public Vector RouteSearchMain(Character2 human, Mapchip start_mapchip, int goMode, int limitCost)
	{
		return null;
	}

	public void SetTenantRoute()
	{
	}

	public bool SetRouteData(Character2 human, Mapchip start_mapchip, Mapchip goal_mapchip)
	{
		return false;
	}

	public void Debug_dispOut_movingData()
	{
	}
}
