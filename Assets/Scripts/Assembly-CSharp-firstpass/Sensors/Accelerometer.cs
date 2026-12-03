using System;
using System.Runtime.InteropServices;

namespace Sensors
{
	public class Accelerometer
	{
		private static bool hasInitialized;

		//[DllImport("accelerometer", CallingConvention = CallingConvention.Cdecl)]
		//[return: MarshalAs(UnmanagedType.I1)]
		public static bool init() {return true;}

		//[DllImport("accelerometer", CallingConvention = CallingConvention.Cdecl)]
		public static void raw(ref IntPtr data) {}

		public static void raw(out AccelData accelData)
		{
            accelData = new AccelData();
        }

		//[DllImport("accelerometer", CallingConvention = CallingConvention.Cdecl)]
		public static void terminate() {}
	}
}
