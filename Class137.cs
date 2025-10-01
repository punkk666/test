using System;
using System.Diagnostics;
using Infinity.WinAPI.WCF;

// Token: 0x0200040B RID: 1035
internal class Class137
{
	// Token: 0x06002DE2 RID: 11746 RVA: 0x00028FC5 File Offset: 0x000271C5
	public Class137(int int_2, int int_3)
	{
		this.int_0 = int_2;
		this.int_1 = int_3;
		this.bool_0 = false;
	}

	// Token: 0x06002DE3 RID: 11747 RVA: 0x00146758 File Offset: 0x00144958
	public void method_0(bool bool_1)
	{
		if (bool_1)
		{
			if (!this.bool_0)
			{
				if (this.stopwatch_0 == null)
				{
					this.stopwatch_0 = GClass180.Delegate347.delegate347_609();
				}
				else
				{
					this.stopwatch_0.Restart();
				}
			}
		}
		else if (this.bool_0)
		{
			if (this.stopwatch_1 == null)
			{
				this.stopwatch_1 = GClass180.Delegate347.delegate347_609();
			}
			else
			{
				this.stopwatch_1.Restart();
			}
		}
		this.bool_0 = bool_1;
	}

	// Token: 0x06002DE4 RID: 11748 RVA: 0x004E6278 File Offset: 0x004E2078
	public bool method_1(int int_2 = -1, int int_3 = -1)
	{
		if (this.stopwatch_0 == null)
		{
			return false;
		}
		long elapsedMilliseconds = this.stopwatch_0.ElapsedMilliseconds;
		long num = ((this.stopwatch_1 != null) ? this.stopwatch_1.ElapsedMilliseconds : (-1L));
		long num2 = elapsedMilliseconds - ((num < elapsedMilliseconds) ? num : 0L);
		long num3 = num - ((elapsedMilliseconds < num) ? elapsedMilliseconds : 0L);
		bool flag = num2 >= (long)((int_2 == -1) ? this.int_0 : int_2);
		bool flag2 = num3 >= (long)((int_3 == -1) ? this.int_1 : int_3);
		if (elapsedMilliseconds >= num)
		{
			return !flag2 && flag;
		}
		return flag || (this.stopwatch_1 != null && !flag2);
	}

	// Token: 0x06002DE5 RID: 11749 RVA: 0x00028FE2 File Offset: 0x000271E2
	internal static object smethod_0()
	{
		return GClass180.Delegate347.delegate347_610();
	}

	// Token: 0x06002DE6 RID: 11750 RVA: 0x00028FEE File Offset: 0x000271EE
	internal int method_2(object object_0)
	{
		return GClass153.Delegate241.delegate241_166(object_0);
	}

	// Token: 0x06002DE7 RID: 11751 RVA: 0x00028FFB File Offset: 0x000271FB
	internal static double smethod_1(object object_0)
	{
		return GClass206.Delegate479.delegate479_2(GClass163.gclass219_0, object_0);
	}

	// Token: 0x06002DE8 RID: 11752 RVA: 0x0002900D File Offset: 0x0002720D
	internal bool method_3(object object_0)
	{
		return Class262.Delegate848.delegate848_233(object_0);
	}

	// Token: 0x06002DE9 RID: 11753 RVA: 0x0002901A File Offset: 0x0002721A
	internal float method_4(object object_0)
	{
		return TCPMessageServerServiceSingletonClient.Delegate0.delegate0_112(object_0);
	}

	// Token: 0x06002DEA RID: 11754 RVA: 0x00029027 File Offset: 0x00027227
	internal void method_5(object object_0, object object_1)
	{
		Class268.Delegate870.delegate870_948(object_0, object_1);
	}

	// Token: 0x06002DEB RID: 11755 RVA: 0x00029035 File Offset: 0x00027235
	internal object method_6(object object_0)
	{
		return GClass226.Delegate545.delegate545_1655(object_0);
	}

	// Token: 0x06002DEC RID: 11756 RVA: 0x00029042 File Offset: 0x00027242
	internal static object smethod_2(object object_0)
	{
		return Class156.Delegate677.delegate677_272(GClass130.class155_0, object_0);
	}

	// Token: 0x06002DED RID: 11757 RVA: 0x00029054 File Offset: 0x00027254
	internal static float smethod_3(object object_0)
	{
		return Class273.Delegate881.delegate881_22(GClass197.class135_0, object_0);
	}

	// Token: 0x06002DEE RID: 11758 RVA: 0x00029066 File Offset: 0x00027266
	internal static void smethod_4(object object_0, object object_1)
	{
		Class202.Delegate763.delegate763_186(GClass14.class146_0, object_0, object_1);
	}

	// Token: 0x06002DEF RID: 11759 RVA: 0x00029079 File Offset: 0x00027279
	internal static void smethod_5(object object_0, long long_0)
	{
		GClass128.Delegate177.delegate177_8(Class277.gclass92_0, object_0, long_0);
	}

	// Token: 0x06002DF0 RID: 11760 RVA: 0x0002908C File Offset: 0x0002728C
	internal object method_7(string string_0)
	{
		return GClass236.Delegate512.delegate512_10(string_0);
	}

	// Token: 0x06002DF1 RID: 11761 RVA: 0x00029099 File Offset: 0x00027299
	internal static void smethod_6(bool bool_1, Class294 class294_0)
	{
		Class291.Delegate912.delegate912_0(Class131.class133_0, bool_1, class294_0);
	}

	// Token: 0x06002DF2 RID: 11762 RVA: 0x000290AC File Offset: 0x000272AC
	internal object method_8(object object_0, string string_0)
	{
		return GClass134.Delegate188.delegate188_10(object_0, string_0);
	}

	// Token: 0x06002DF3 RID: 11763 RVA: 0x000290BA File Offset: 0x000272BA
	internal void method_9(object object_0)
	{
		GClass69.Delegate115.delegate115_127(object_0);
	}

	// Token: 0x06002DF4 RID: 11764 RVA: 0x000290C7 File Offset: 0x000272C7
	internal static object smethod_7()
	{
		return GClass180.Delegate347.delegate347_611();
	}

	// Token: 0x040033A0 RID: 13216
	private readonly int int_0;

	// Token: 0x040033A1 RID: 13217
	private readonly int int_1;

	// Token: 0x040033A2 RID: 13218
	private bool bool_0;

	// Token: 0x040033A3 RID: 13219
	private Stopwatch stopwatch_0;

	// Token: 0x040033A4 RID: 13220
	private Stopwatch stopwatch_1;

	// Token: 0x040033A5 RID: 13221
	public static GClass109 gclass109_0;

	// Token: 0x040033A6 RID: 13222
	internal static readonly GClass48 gclass48_0;

	// Token: 0x040033A7 RID: 13223
	public static GClass35 gclass35_0;

	// Token: 0x040033A8 RID: 13224
	internal static readonly GClass129 gclass129_0;

	// Token: 0x040033A9 RID: 13225
	internal static readonly GClass156 gclass156_0;

	// Token: 0x040033AA RID: 13226
	public static GClass195 gclass195_0;

	// Token: 0x040033AB RID: 13227
	internal static readonly GClass208 gclass208_0;

	// Token: 0x040033AC RID: 13228
	public static GClass212 gclass212_0;

	// Token: 0x040033AD RID: 13229
	public static GClass230 gclass230_0;

	// Token: 0x040033AE RID: 13230
	public static Class124 class124_0;

	// Token: 0x040033AF RID: 13231
	public static Class162 class162_0;

	// Token: 0x040033B0 RID: 13232
	public static Class184 class184_0;

	// Token: 0x040033B1 RID: 13233
	internal static readonly Exception0 exception0_0;

	// Token: 0x040033B2 RID: 13234
	internal static readonly Class232 class232_0;

	// Token: 0x040033B3 RID: 13235
	public static Class263 class263_0;

	// Token: 0x0200040C RID: 1036
	internal sealed class Delegate609 : MulticastDelegate
	{
		// Token: 0x06002DF5 RID: 11765
		internal extern Delegate609(object object_0, IntPtr intptr_0);

		// Token: 0x06002DF6 RID: 11766
		internal extern void Invoke(object object_0, float float_0, float float_1, float float_2, ref float float_3, ref float float_4);

		// Token: 0x06002DF7 RID: 11767 RVA: 0x00146868 File Offset: 0x00144A68
		static Delegate609()
		{
			GClass135.smethod_59(fieldof(Class137.Delegate609.delegate609_3).FieldHandle, 254, 42, 0, 8, 16, 24);
			GClass194.smethod_101(fieldof(Class137.Delegate609.delegate609_2).FieldHandle, 222, 42, 0, 8, 16, 24);
			GClass166.smethod_28(fieldof(Class137.Delegate609.delegate609_1).FieldHandle, 23, 42, 0, 8, 16, 24);
			GClass194.smethod_101(fieldof(Class137.Delegate609.delegate609_0).FieldHandle, 219, 42, 0, 8, 16, 24);
		}

		// Token: 0x040033B4 RID: 13236
		[GClass115.Attribute3(-1021530073)]
		internal static Class137.Delegate609 delegate609_0;

		// Token: 0x040033B5 RID: 13237
		[GClass135.Attribute5(-1916098322)]
		internal static Class137.Delegate609 delegate609_1;

		// Token: 0x040033B6 RID: 13238
		[GClass113.Attribute1(-1141016327)]
		internal static Class137.Delegate609 delegate609_2;

		// Token: 0x040033B7 RID: 13239
		[GClass43.Attribute8(1619163615)]
		internal static Class137.Delegate609 delegate609_3;
	}
}
