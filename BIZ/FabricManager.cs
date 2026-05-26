using BIZ.Managers;

namespace BIZ.Managers
{
	public static class FabricManager
	{
		public static object ObtenerManager<T>() where T:class
		{
			switch (typeof(T).Name)
			{
				
				default:
					return null;
			}
		}
		
	}
}
