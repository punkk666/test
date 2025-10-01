using System;
using System.Runtime.CompilerServices;
using Infinity.WinAPI.WCF;
using Turbo.Plugins;

// Token: 0x020004D1 RID: 1233
internal class Class194 : IWorldCoordinate
{
	// Token: 0x170007C8 RID: 1992
	// (get) Token: 0x06003B5F RID: 15199 RVA: 0x00035C9F File Offset: 0x00033E9F
	// (set) Token: 0x06003B60 RID: 15200 RVA: 0x00035CA7 File Offset: 0x00033EA7
	public float X { get; private set; }

	// Token: 0x170007C9 RID: 1993
	// (get) Token: 0x06003B61 RID: 15201 RVA: 0x00035CB0 File Offset: 0x00033EB0
	// (set) Token: 0x06003B62 RID: 15202 RVA: 0x00035CB8 File Offset: 0x00033EB8
	public float Y { get; private set; }

	// Token: 0x170007CA RID: 1994
	// (get) Token: 0x06003B63 RID: 15203 RVA: 0x00035CC1 File Offset: 0x00033EC1
	// (set) Token: 0x06003B64 RID: 15204 RVA: 0x00035CC9 File Offset: 0x00033EC9
	public float Z { get; private set; }

	// Token: 0x06003B65 RID: 15205 RVA: 0x00035CD2 File Offset: 0x00033ED2
	public Class194(Class294.Class306 class306_1, float float_3, float float_4, float float_5)
	{
		this.class306_0 = class306_1;
		Class127.Delegate577.delegate577_27(this, float_3);
		Class127.Delegate577.delegate577_28(this, float_4);
		Class127.Delegate577.delegate577_29(this, float_5);
	}

	// Token: 0x06003B66 RID: 15206 RVA: 0x00160D14 File Offset: 0x0015EF14
	public float XYDistanceTo(IWorldCoordinate otherCoordinate)
	{
		float num = otherCoordinate.X - this.X;
		float num2 = otherCoordinate.Y - this.Y;
		return (float)GClass168.Delegate304.smethod_1((double)(num * num + num2 * num2));
	}

	// Token: 0x06003B67 RID: 15207 RVA: 0x00160D4C File Offset: 0x0015EF4C
	public float XYDistanceTo(float x, float y)
	{
		float num = x - this.X;
		float num2 = y - this.Y;
		return (float)GClass168.Delegate304.smethod_1((double)(num * num + num2 * num2));
	}

	// Token: 0x06003B68 RID: 15208 RVA: 0x00160D78 File Offset: 0x0015EF78
	public float XYZDistanceTo(float x, float y, float z)
	{
		float num = x - this.X;
		float num2 = y - this.Y;
		float num3 = z - this.Z;
		return (float)GClass168.Delegate304.smethod_1((double)(num * num + num2 * num2 + num3 * num3));
	}

	// Token: 0x06003B69 RID: 15209 RVA: 0x00160DB0 File Offset: 0x0015EFB0
	public float XYZDistanceTo(IWorldCoordinate otherWorldCoordinate)
	{
		float num = otherWorldCoordinate.X - this.X;
		float num2 = otherWorldCoordinate.Y - this.Y;
		float num3 = otherWorldCoordinate.Z - this.Z;
		return (float)GClass168.Delegate304.smethod_1((double)(num * num + num2 * num2 + num3 * num3));
	}

	// Token: 0x06003B6A RID: 15210 RVA: 0x00160DF8 File Offset: 0x0015EFF8
	public override string ToString()
	{
		return GClass135.Delegate192.smethod_9(new string[]
		{
			this.X.ToString("F3", GClass180.Delegate347.delegate347_721()),
			", ",
			this.Y.ToString("F3", GClass180.Delegate347.delegate347_721()),
			", ",
			this.Z.ToString("F1", GClass180.Delegate347.delegate347_721())
		});
	}

	// Token: 0x06003B6B RID: 15211 RVA: 0x00160E80 File Offset: 0x0015F080
	public string ToStringCompact()
	{
		return GClass135.Delegate192.smethod_9(new string[]
		{
			this.X.ToString("F0", GClass180.Delegate347.delegate347_721()),
			",",
			this.Y.ToString("F0", GClass180.Delegate347.delegate347_721()),
			",",
			this.Z.ToString("F0", GClass180.Delegate347.delegate347_721())
		});
	}

	// Token: 0x06003B6C RID: 15212 RVA: 0x00160F08 File Offset: 0x0015F108
	public string ToStringCompactPrecise()
	{
		return GClass135.Delegate192.smethod_9(new string[]
		{
			this.X.ToString("F1", GClass180.Delegate347.delegate347_721()),
			",",
			this.Y.ToString("F1", GClass180.Delegate347.delegate347_721()),
			",",
			this.Z.ToString("F1", GClass180.Delegate347.delegate347_721())
		});
	}

	// Token: 0x170007CB RID: 1995
	// (get) Token: 0x06003B6D RID: 15213 RVA: 0x00035D06 File Offset: 0x00033F06
	public bool IsValid
	{
		get
		{
			return this.X != 0f || this.Y != 0f || this.Z != 0f;
		}
	}

	// Token: 0x06003B6E RID: 15214 RVA: 0x00035D34 File Offset: 0x00033F34
	public void Set(float x, float y, float z)
	{
		Class127.Delegate577.delegate577_27(this, x);
		Class127.Delegate577.delegate577_28(this, y);
		Class127.Delegate577.delegate577_29(this, z);
	}

	// Token: 0x06003B6F RID: 15215 RVA: 0x00035D5A File Offset: 0x00033F5A
	public void Set(IWorldCoordinate otherCoordinate)
	{
		Class127.Delegate577.delegate577_27(this, otherCoordinate.X);
		Class127.Delegate577.delegate577_28(this, otherCoordinate.Y);
		Class127.Delegate577.delegate577_29(this, otherCoordinate.Z);
	}

	// Token: 0x06003B70 RID: 15216 RVA: 0x00160F90 File Offset: 0x0015F190
	public void Add(IWorldCoordinate otherCoordinate)
	{
		Class127.Delegate577.delegate577_27(this, this.X + otherCoordinate.X);
		Class127.Delegate577.delegate577_28(this, this.Y + otherCoordinate.Y);
		Class127.Delegate577.delegate577_29(this, this.Z + otherCoordinate.Z);
	}

	// Token: 0x06003B71 RID: 15217 RVA: 0x00035D8F File Offset: 0x00033F8F
	public IWorldCoordinate Offset(float x, float y, float z)
	{
		return Class182.Delegate723.delegate723_6(this.class306_0, this.X + x, this.Y + y, this.Z + z);
	}

	// Token: 0x06003B72 RID: 15218 RVA: 0x00035DB9 File Offset: 0x00033FB9
	public bool Equals(IWorldCoordinate otherWorldCoordinate)
	{
		return otherWorldCoordinate.X == this.X && otherWorldCoordinate.Y == this.Y && otherWorldCoordinate.Z == this.Z;
	}

	// Token: 0x06003B73 RID: 15219 RVA: 0x00035DE7 File Offset: 0x00033FE7
	public float ZDiffTo(IWorldCoordinate wc)
	{
		return GClass219.Delegate520.delegate520_8(wc.Z - this.Z);
	}

	// Token: 0x06003B74 RID: 15220 RVA: 0x00035E00 File Offset: 0x00034000
	public IScreenCoordinate ToScreenCoordinate(bool raw = false, bool precise = false)
	{
		return this.class306_0.WorldToScreenCoordinate(this.X, this.Y, this.Z, raw, precise);
	}

	// Token: 0x06003B75 RID: 15221 RVA: 0x00035E21 File Offset: 0x00034021
	public void SetScreenCoordinate(IScreenCoordinate sc, bool raw = false, bool precise = false)
	{
		this.class306_0.SetScreenCoordinate(sc, this.X, this.Y, this.Z, raw, precise);
	}

	// Token: 0x06003B76 RID: 15222 RVA: 0x00160FE8 File Offset: 0x0015F1E8
	public bool IsOnScreen(double r = 1.0)
	{
		if (this.class306_0.class294_0.bool_1)
		{
			float num;
			float num2;
			this.class306_0.WorldToScreenCoordinate(this.X, this.Y, this.Z, out num, out num2);
			return num >= 0f && num2 >= 0f && num <= (float)this.class306_0.Size.Width && num2 <= (float)this.class306_0.Size.Height;
		}
		float num3 = this.X - this.class306_0.Center.X;
		float num4 = this.Y - this.class306_0.Center.Y;
		float num5 = this.Z - this.class306_0.Center.Z;
		float num6 = -0.515f * num3 + -0.514f * num4 + -0.686f * num5 + 97.985f;
		if (num6 < 1f)
		{
			num6 = 1f;
		}
		GClass219.Delegate520 delegate520_ = GClass219.Delegate520.delegate520_8;
		float num7 = (-1.682f * num3 + 1.683f * num4 + 0.007045f) / num6 / this.class306_0.Aspect;
		float num8 = (-1.54f * num3 + -1.539f * num4 + 2.307f * num5 + 6.161f) / num6;
		float num9 = (-0.515f * num3 + -0.514f * num4 + -0.686f * num5 + 97.002f) / num6;
		return (double)delegate520_(num7) < r && (double)GClass219.Delegate520.delegate520_8(num8) < r && num9 > 0f;
	}

	// Token: 0x06003B77 RID: 15223 RVA: 0x00035E43 File Offset: 0x00034043
	internal static void smethod_0(object object_0, float float_3)
	{
		Class127.Delegate577.delegate577_30(object_0, float_3);
	}

	// Token: 0x06003B78 RID: 15224 RVA: 0x00035E51 File Offset: 0x00034051
	internal static void smethod_1(object object_0, float float_3)
	{
		Class127.Delegate577.delegate577_31(object_0, float_3);
	}

	// Token: 0x06003B79 RID: 15225 RVA: 0x00035E5F File Offset: 0x0003405F
	internal static void smethod_2(object object_0, float float_3)
	{
		Class127.Delegate577.delegate577_32(object_0, float_3);
	}

	// Token: 0x06003B7A RID: 15226 RVA: 0x00035E6D File Offset: 0x0003406D
	internal static double smethod_3(double double_0)
	{
		return GClass168.Delegate304.delegate304_71(double_0);
	}

	// Token: 0x06003B7B RID: 15227 RVA: 0x00035E7A File Offset: 0x0003407A
	internal static object smethod_4()
	{
		return GClass180.Delegate347.delegate347_722();
	}

	// Token: 0x06003B7C RID: 15228 RVA: 0x00035E86 File Offset: 0x00034086
	internal static string smethod_5(string[] string_0)
	{
		return GClass135.Delegate192.delegate192_23(string_0);
	}

	// Token: 0x06003B7D RID: 15229 RVA: 0x00035E93 File Offset: 0x00034093
	internal static object smethod_6(object object_0, float float_3, float float_4, float float_5)
	{
		return Class182.Delegate723.delegate723_7(object_0, float_3, float_4, float_5);
	}

	// Token: 0x06003B7E RID: 15230 RVA: 0x00035EA3 File Offset: 0x000340A3
	internal static float smethod_7(float float_3)
	{
		return GClass219.Delegate520.delegate520_9(float_3);
	}

	// Token: 0x06003B7F RID: 15231 RVA: 0x00035EB0 File Offset: 0x000340B0
	internal static string smethod_8(string string_0, string string_1)
	{
		return GClass218.Delegate515.delegate515_4(GClass69.class246_0, string_0, string_1);
	}

	// Token: 0x06003B80 RID: 15232 RVA: 0x00035EC3 File Offset: 0x000340C3
	internal void method_3(object object_0, int int_0)
	{
		Class139.Delegate617.delegate617_72(object_0, int_0);
	}

	// Token: 0x06003B81 RID: 15233 RVA: 0x00035ED1 File Offset: 0x000340D1
	internal static void smethod_9(object object_0, object object_1)
	{
		Class202.Delegate763.delegate763_222(TCPMessageServerServiceSingletonClient.class291_0, object_0, object_1);
	}

	// Token: 0x06003B82 RID: 15234 RVA: 0x00035EE4 File Offset: 0x000340E4
	internal object method_4(object object_0)
	{
		return GClass226.Delegate545.delegate545_1764(object_0);
	}

	// Token: 0x06003B83 RID: 15235 RVA: 0x00035EF1 File Offset: 0x000340F1
	internal static void smethod_10(object object_0, object object_1)
	{
		Class202.Delegate763.delegate763_223(Class233.gclass161_0, object_0, object_1);
	}

	// Token: 0x06003B84 RID: 15236 RVA: 0x00035F04 File Offset: 0x00034104
	internal object method_5(string string_0, bool bool_0, ref string string_1, int int_0)
	{
		return GClass229.Delegate561.delegate561_0(string_0, bool_0, ref string_1, int_0);
	}

	// Token: 0x06003B85 RID: 15237 RVA: 0x00035F15 File Offset: 0x00034115
	internal object method_6()
	{
		return GClass180.Delegate347.delegate347_723();
	}

	// Token: 0x06003B86 RID: 15238 RVA: 0x00035F21 File Offset: 0x00034121
	internal void method_7(object object_0, object object_1)
	{
		Class268.Delegate870.delegate870_1015(object_0, object_1);
	}

	// Token: 0x06003B87 RID: 15239 RVA: 0x00035F2F File Offset: 0x0003412F
	internal static object smethod_11()
	{
		return GClass226.Delegate545.delegate545_1765(GClass152.class185_0);
	}

	// Token: 0x06003B88 RID: 15240 RVA: 0x00035F40 File Offset: 0x00034140
	internal bool method_8(object object_0)
	{
		return Class262.Delegate848.delegate848_244(object_0);
	}

	// Token: 0x06003B89 RID: 15241 RVA: 0x00035F4D File Offset: 0x0003414D
	internal static long smethod_12(object object_0)
	{
		return GClass217.Delegate509.delegate509_15(Class212.class290_0, object_0);
	}

	// Token: 0x06003B8A RID: 15242 RVA: 0x00035F5F File Offset: 0x0003415F
	internal static object smethod_13()
	{
		return GClass226.Delegate545.delegate545_1766(Class176.gclass31_0);
	}

	// Token: 0x06003B8B RID: 15243 RVA: 0x00035F70 File Offset: 0x00034170
	internal static void smethod_14(object object_0, float float_3)
	{
		Class127.Delegate577.delegate577_33(object_0, float_3);
	}

	// Token: 0x06003B8C RID: 15244 RVA: 0x00035F7E File Offset: 0x0003417E
	internal static void smethod_15(object object_0, float float_3)
	{
		Class127.Delegate577.delegate577_34(object_0, float_3);
	}

	// Token: 0x06003B8D RID: 15245 RVA: 0x00035F8C File Offset: 0x0003418C
	internal static void smethod_16(object object_0, float float_3)
	{
		Class127.Delegate577.delegate577_35(object_0, float_3);
	}

	// Token: 0x06003B8E RID: 15246 RVA: 0x000272CF File Offset: 0x000254CF
	internal static double smethod_17(double double_0)
	{
		return GClass168.Delegate304.delegate304_61(double_0);
	}

	// Token: 0x06003B8F RID: 15247 RVA: 0x0000E498 File Offset: 0x0000C698
	internal static object smethod_18()
	{
		return GClass180.Delegate347.delegate347_13();
	}

	// Token: 0x06003B90 RID: 15248 RVA: 0x00018B05 File Offset: 0x00016D05
	internal static string smethod_19(string[] string_0)
	{
		return GClass135.Delegate192.delegate192_2(string_0);
	}

	// Token: 0x06003B91 RID: 15249 RVA: 0x00028F3C File Offset: 0x0002713C
	internal static object smethod_20(object object_0, float float_3, float float_4, float float_5)
	{
		return Class182.Delegate723.delegate723_3(object_0, float_3, float_4, float_5);
	}

	// Token: 0x06003B92 RID: 15250 RVA: 0x0001DC30 File Offset: 0x0001BE30
	internal static float smethod_21(float float_3)
	{
		return GClass219.Delegate520.delegate520_3(float_3);
	}

	// Token: 0x04003D8A RID: 15754
	private readonly Class294.Class306 class306_0;

	// Token: 0x04003D8B RID: 15755
	[CompilerGenerated]
	private float float_0;

	// Token: 0x04003D8C RID: 15756
	[CompilerGenerated]
	private float float_1;

	// Token: 0x04003D8D RID: 15757
	[CompilerGenerated]
	private float float_2;

	// Token: 0x04003D8E RID: 15758
	public static GClass13 gclass13_0;

	// Token: 0x04003D8F RID: 15759
	public static GClass104 gclass104_0;

	// Token: 0x04003D90 RID: 15760
	internal static readonly GClass118 gclass118_0;

	// Token: 0x04003D91 RID: 15761
	internal static readonly GClass219 gclass219_0;

	// Token: 0x04003D92 RID: 15762
	internal static readonly GClass238 gclass238_0;

	// Token: 0x04003D93 RID: 15763
	public static Class164 class164_0;

	// Token: 0x04003D94 RID: 15764
	public static Class268 class268_0;

	// Token: 0x020004D2 RID: 1234
	internal sealed class Delegate742 : MulticastDelegate
	{
		// Token: 0x06003B93 RID: 15251
		internal extern Delegate742(object object_0, IntPtr intptr_0);

		// Token: 0x06003B94 RID: 15252
		internal extern object Invoke(int int_0, int int_1);

		// Token: 0x06003B95 RID: 15253 RVA: 0x00161174 File Offset: 0x0015F374
		static Delegate742()
		{
			GClass97.smethod_11(fieldof(Class194.Delegate742.delegate742_9).FieldHandle, 137, 42, 0, 8, 16, 24);
			GClass150.smethod_63(fieldof(Class194.Delegate742.delegate742_8).FieldHandle, 236, 42, 0, 8, 16, 24);
			GClass150.smethod_63(fieldof(Class194.Delegate742.delegate742_7).FieldHandle, 4, 42, 0, 8, 16, 24);
			GClass97.smethod_11(fieldof(Class194.Delegate742.delegate742_6).FieldHandle, 248, 42, 0, 8, 16, 24);
			GClass121.smethod_73(fieldof(Class194.Delegate742.delegate742_5).FieldHandle, 172, 42, 0, 8, 16, 24);
			GClass29.smethod_37(fieldof(Class194.Delegate742.delegate742_4).FieldHandle, 127, 42, 0, 8, 16, 24);
			GClass222.smethod_31(fieldof(Class194.Delegate742.delegate742_3).FieldHandle, 34, 42, 0, 8, 16, 24);
			GClass240.smethod_46(fieldof(Class194.Delegate742.delegate742_2).FieldHandle, 181, 42, 0, 8, 16, 24);
			GClass207.smethod_34(fieldof(Class194.Delegate742.delegate742_1).FieldHandle, 24, 42, 0, 8, 16, 24);
			GClass98.smethod_8(fieldof(Class194.Delegate742.delegate742_0).FieldHandle, 85, 42, 0, 8, 16, 24);
		}

		// Token: 0x04003D95 RID: 15765
		[GClass115.Attribute3(-1971507855)]
		internal static Class194.Delegate742 delegate742_0;

		// Token: 0x04003D96 RID: 15766
		[Class129.Attribute22(1399646664)]
		internal static Class194.Delegate742 delegate742_1;

		// Token: 0x04003D97 RID: 15767
		[GClass207.Attribute19(-1047024982)]
		internal static Class194.Delegate742 delegate742_2;

		// Token: 0x04003D98 RID: 15768
		[GClass115.Attribute3(-1105138731)]
		internal static Class194.Delegate742 delegate742_3;

		// Token: 0x04003D99 RID: 15769
		[GClass81.Attribute12(-2078584793)]
		internal static Class194.Delegate742 delegate742_4;

		// Token: 0x04003D9A RID: 15770
		[Class284.Attribute34(-1414658166)]
		internal static Class194.Delegate742 delegate742_5;

		// Token: 0x04003D9B RID: 15771
		[GClass202.Attribute15(-1860794587)]
		internal static Class194.Delegate742 delegate742_6;

		// Token: 0x04003D9C RID: 15772
		[Class202.Attribute25(-188351690)]
		internal static Class194.Delegate742 delegate742_7;

		// Token: 0x04003D9D RID: 15773
		[GClass91.Attribute13(-1810588004)]
		internal static Class194.Delegate742 delegate742_8;

		// Token: 0x04003D9E RID: 15774
		[GClass207.Attribute19(912025002)]
		internal static Class194.Delegate742 delegate742_9;
	}

	// Token: 0x020004D3 RID: 1235
	internal sealed class Delegate743 : MulticastDelegate
	{
		// Token: 0x06003B96 RID: 15254
		internal extern Delegate743(object object_0, IntPtr intptr_0);

		// Token: 0x06003B97 RID: 15255
		internal extern bool Invoke(IController icontroller_0, IWorldCoordinate iworldCoordinate_0, IWorldCoordinate iworldCoordinate_1, IWorldCoordinate iworldCoordinate_2, IWorldCoordinate iworldCoordinate_3, float float_0);

		// Token: 0x06003B98 RID: 15256 RVA: 0x00161258 File Offset: 0x0015F458
		static Delegate743()
		{
			GClass13.smethod_28(fieldof(Class194.Delegate743.delegate743_3).FieldHandle, 115, 42, 0, 8, 16, 24);
			GClass125.smethod_69(fieldof(Class194.Delegate743.delegate743_2).FieldHandle, 45, 42, 0, 8, 16, 24);
			Class256.smethod_11(fieldof(Class194.Delegate743.delegate743_1).FieldHandle, 93, 42, 0, 8, 16, 24);
			GClass194.smethod_101(fieldof(Class194.Delegate743.delegate743_0).FieldHandle, 69, 42, 0, 8, 16, 24);
		}

		// Token: 0x04003D9F RID: 15775
		[GClass113.Attribute1(-817508177)]
		internal static Class194.Delegate743 delegate743_0;

		// Token: 0x04003DA0 RID: 15776
		[Class197.Attribute24(1132115758)]
		internal static Class194.Delegate743 delegate743_1;

		// Token: 0x04003DA1 RID: 15777
		[GClass114.Attribute2(-1835998104)]
		internal static Class194.Delegate743 delegate743_2;

		// Token: 0x04003DA2 RID: 15778
		[GClass114.Attribute2(549890056)]
		internal static Class194.Delegate743 delegate743_3;
	}

	// Token: 0x020004D4 RID: 1236
	internal sealed class Delegate744 : MulticastDelegate
	{
		// Token: 0x06003B99 RID: 15257
		internal extern Delegate744(object object_0, IntPtr intptr_0);

		// Token: 0x06003B9A RID: 15258
		internal extern ITownBanner[] Invoke(object object_0, object object_1);

		// Token: 0x06003B9B RID: 15259 RVA: 0x00035F9A File Offset: 0x0003419A
		static Delegate744()
		{
			GClass125.smethod_69(fieldof(Class194.Delegate744.delegate744_0).FieldHandle, 141, 42, 0, 8, 16, 24);
		}

		// Token: 0x04003DA3 RID: 15779
		[GClass135.Attribute5(281256976)]
		internal static Class194.Delegate744 delegate744_0;
	}
}
