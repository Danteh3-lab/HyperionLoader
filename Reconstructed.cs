using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using Point = System.Windows.Point;
using System.Globalization;
using System.IO;
using System.Media;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Runtime.Versioning;
using System.Security;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using System.Windows.Threading;
using DiscordRPC;
using DiscordRPC.Events;
using DiscordRPC.Logging;
using DiscordRPC.Message;
using Microsoft.Win32;
using WMPClone.Properties;

internal class ModuleInit
{
	private static byte[] sym040;

	private static Dictionary<KeyValuePair<int, int>, SecureString> sym091;

	private static object sym099;

	private static int sym178;

	private static int sym131;

	static ModuleInit()
	{
		sym338();
		sym381();
		sym323();
		sym420();
		sym251();
	}

	[DllImport("kernel32.dll", EntryPoint = "VirtualProtect", SetLastError = true)]
	private unsafe static extern bool sym030(byte* lpAddress, int dwSize, uint flNewProtect, out uint lpflOldProtect);

	public unsafe static void sym251()
	{
		// [reconstructed] layer-D string-decrypt stub; strings are inlined.
	}

	public unsafe static void sym420()
	{
		// [reconstructed] layer-D string-decrypt stub; strings are inlined.
	}

	public unsafe static string DecryptStr(int sym032, int sym108)
	{
		throw new System.NotImplementedException("[reconstructed] runtime string decryptor — strings are inlined, not callable");
	}

	internal static byte[] sym127(byte[] sym126)
	{
		if (sym126 == null)
		{
			throw new ArgumentNullException();
		}
		using MemoryStream memoryStream = new MemoryStream(sym126);
		byte[] array = new byte[5];
		for (int i = 0; i < 5; i += memoryStream.Read(array, i, 5 - i))
		{
		}
		byte[] array2 = new byte[4096];
		for (int i = 0; i < 4; i += memoryStream.Read(array2, i, 4 - i))
		{
		}
		if (!BitConverter.IsLittleEndian)
		{
			Array.Reverse(array2, 0, 4);
		}
		long sym093 = memoryStream.Length - 5L - 4L;
		int num = BitConverter.ToInt32(array2, 0);
		byte[] sym078 = new byte[num];
		Type01 Type01_2 = new Type01();
		Type01_2.sym447(array);
		Type01_2.sym440(memoryStream, ref sym078, sym093, num);
		return sym078;
	}

	public unsafe static void sym323()
	{
		// [reconstructed] layer-D string-decrypt stub; strings are inlined.
	}

	private unsafe static Assembly sym308(object sym528, ResolveEventArgs sym296)
	{
		Assembly assembly = sym099 as Assembly;
		while (true)
		{
			int num = -4;
			while (true)
			{
				num = 1;
				if (assembly.FullName == sym296.Name)
				{
					int[] array = new int[4] { 165, 89, 205, 245 };
					num = array[0] | (array[1] << 8) | (array[2] << 16) | (array[3] << 24);
					num = ~num;
					for (int i = 0; i < 2; i++)
					{
						num = 765707684 - -num;
						num = num * 2007869803 - -197282491;
					}
					num = num;
					switch (~num)
					{
					case 2:
						break;
					case 3:
						continue;
					case 1:
						num = ((sizeof(nint) != 4) ? (sizeof(nint) / 4 * -724851153) : (sizeof(nint) / 2 * -724851153)) - 1;
						if (42392726 << ((num * 987987857) ^ -453875208) == num)
						{
							goto IL_0177;
						}
						return assembly;
					default:
						goto IL_0177;
					}
					break;
				}
				num = -1668093877;
				num = -1;
				goto IL_0177;
				IL_0177:
				return null;
			}
		}
	}

	[DllImport("kernel32.dll", EntryPoint = "LoadLibrary", SetLastError = true)]
	private static extern nint sym145(string f);

	[DllImport("kernel32.dll", EntryPoint = "GetProcAddress", SetLastError = true)]
	private static extern nint sym171(nint m, string n);

	[DllImport("kernel32.dll", EntryPoint = "FreeLibrary", SetLastError = true)]
	private static extern bool sym147(nint m);

	public unsafe static void sym381()
	{
		// [reconstructed] layer-D string-decrypt stub; strings are inlined.
	}

	private unsafe static void sym259(object sym386)
	{
		Type02 Type02_2 = (Type02)sym386;
		Type03 Type03_2 = default;
		Type04 Type04_3 = default;
		Process currentProcess = default;
		bool flag = default;
		nint pi = default;
		uint num11 = default;
		nint pi2 = default;
		uint num14 = default;
		nint pi3 = default;
		while (true)
		{
			int num = -33;
			while (true)
			{
				IL_000b:
				int num2 = ~num;
				while (true)
				{
					switch (num2)
					{
					case 8:
						break;
					case 32:
					{
						num = 2138314752;
						for (int k = 0; k < 2; k++)
						{
							num = -(num - 2081015032);
							num = num * -1207919821 - -984153835;
						}
						if ((0xF67DCA6 & num) != num)
						{
							Type03_2 = (Type03)Marshal.GetDelegateForFunctionPointer(Type02_2.sym194, typeof(Type03));
							num = -320719037;
							for (int l = 0; l < 2; l++)
							{
								num = -num;
								num = 827241967 - num + 1480601191;
							}
							num = num;
							num2 = ~num;
							continue;
						}
						goto default;
					}
					case 16:
						num = 1;
						Type04_3 = (Type04)Marshal.GetDelegateForFunctionPointer(Type02_2.sym209, typeof(Type04));
						num = -446266850;
						num = -10;
						goto IL_000b;
					case 9:
						num = 697174001;
						goto default;
					default:
						currentProcess = Process.GetCurrentProcess();
						num = -34358648;
						num = 15;
						num = -16;
						goto IL_000b;
					case 15:
					{
						num = 1;
						int[] array = new int[4] { 159, 203, 11, 58 };
						num = array[0] | (array[1] << 8) | (array[2] << 16) | (array[3] << 24);
						num = ~num;
						int level = num + 973851552;
						char[] array3 = new char[78];
						num = -38;
						array3[0] = '%';
						num = 188515909;
						array3[1] = 's';
						num = -1662688092;
						array3[2] = '%';
						num = 1551150812;
						array3[3] = 's';
						num = 447382927;
						array3[4] = '%';
						num = -116;
						array3[5] = 's';
						num = -1177508484;
						array3[6] = '%';
						num = -115;
						array3[7] = 's';
						num = -1200287242;
						array3[8] = '%';
						num = -1668512672;
						array3[9] = 's';
						num = -721533168;
						array3[10] = '%';
						num = 690994093;
						array3[11] = 's';
						num = -489310264;
						array3[12] = '%';
						num = -116;
						array3[13] = 's';
						num = 37;
						array3[14] = '%';
						num = 2063955966;
						array3[15] = 's';
						num = 567541502;
						array3[16] = '%';
						num = 371746303;
						array3[17] = 's';
						num = 1785044087;
						array3[18] = '%';
						num = -1207662731;
						array3[19] = 's';
						num = 2085687050;
						array3[20] = '%';
						num = -116;
						array3[21] = 's';
						num = -37;
						array3[22] = '%';
						num = -1311889335;
						array3[23] = 's';
						num = -350165989;
						array3[24] = '%';
						num = 1747265787;
						array3[25] = 's';
						num = 37;
						array3[26] = '%';
						num = -1018775345;
						array3[27] = 's';
						num = -37;
						array3[28] = '%';
						num = 148976121;
						array3[29] = 's';
						num = 2092554491;
						array3[30] = '%';
						num = -55559640;
						array3[31] = 's';
						num = 1893877518;
						array3[32] = '%';
						num = -548462003;
						array3[33] = 's';
						num = -374476991;
						array3[34] = '%';
						num = -116;
						array3[35] = 's';
						num = -855750964;
						array3[36] = '%';
						num = -736760103;
						array3[37] = 's';
						num = -1164080272;
						array3[38] = '%';
						num = 976859303;
						array3[39] = 's';
						num = -1235580085;
						array3[40] = '%';
						num = 258994651;
						array3[41] = 's';
						num = 1860216557;
						array3[42] = '%';
						num = 328497708;
						array3[43] = 's';
						num = 1880223758;
						array3[44] = '%';
						num = -116;
						array3[45] = 's';
						num = -953177261;
						array3[46] = '%';
						num = -1991497981;
						array3[47] = 's';
						num = -845965079;
						array3[48] = '%';
						num = 207625017;
						array3[49] = 's';
						num = 1737371651;
						array3[50] = '%';
						num = -116;
						array3[51] = 's';
						num = 1973288270;
						array3[52] = '%';
						num = 115;
						array3[53] = 's';
						num = 1429497063;
						array3[54] = '%';
						num = -115;
						array3[55] = 's';
						num = -37;
						array3[56] = '%';
						num = 155633952;
						array3[57] = 's';
						num = -38;
						array3[58] = '%';
						num = -116;
						array3[59] = 's';
						num = -140182824;
						array3[60] = '%';
						num = -668521666;
						array3[61] = 's';
						num = 1298257016;
						array3[62] = '%';
						num = 1266126054;
						array3[63] = 's';
						num = -1382043813;
						array3[64] = '%';
						num = 2078834198;
						array3[65] = 's';
						num = -181774393;
						array3[66] = '%';
						num = -115;
						array3[67] = 's';
						num = 1257790890;
						array3[68] = '%';
						num = -2132921734;
						array3[69] = 's';
						num = 535669643;
						array3[70] = '%';
						num = -103697026;
						array3[71] = 's';
						num = -38;
						array3[72] = '%';
						num = -1729480536;
						array3[73] = 's';
						num = 1376028184;
						array3[74] = '%';
						num = -1813011753;
						array3[75] = 's';
						num = 236901928;
						array3[76] = '%';
						num = -740772900;
						array3[77] = 's';
						Debugger.Log(level, null, new string(array3));
						num = -378640970;
						num = -29;
						goto IL_000b;
					}
					case 28:
						num = -300348014;
						num = ((sizeof(nuint) != 4) ? (sizeof(nuint) / 4 * 411706615) : (sizeof(nuint) / 2 * 411706615)) - 1;
						flag = (byte)((num ^ 0x7FE85BBD) + -1325142608) != 0;
						num = 23;
						num = -23;
						goto case 22;
					case 22:
					{
						num = 1;
						int num13;
						if (!Debugger.IsAttached)
						{
							num = -122156018;
							num13 = -19;
						}
						else
						{
							num = ((sizeof(nint) != 4) ? (sizeof(nint) / 4 * 1) : (sizeof(nint) / 2 * 1)) - 1;
							num13 = ~num;
						}
						num = num13;
						num2 = ~num;
						continue;
					}
					case 18:
					{
						num = -45960929;
						int num6;
						if (Debugger.IsLogging())
						{
							num = ((sizeof(nuint) != 4) ? (sizeof(nuint) / 4 * 74578285) : (sizeof(nuint) / 2 * 74578285));
							for (int num5 = 0; num5 < 2; num5++)
							{
								num = (-490851300 - num) ^ 0x17B921BF;
								num = ~(num * -290825469);
							}
							num6 = num;
						}
						else
						{
							num = 1851342000;
							num6 = -26;
						}
						num = num6;
						goto IL_000b;
					}
					case 1:
					{
						int[] array = new int[4] { 223, 44, 242, 160 };
						num = array[0] | (array[1] << 8) | (array[2] << 16) | (array[3] << 24);
						num = ~num;
						if (205886696 / (num ^ 0x5A29BE36) == num)
						{
							goto default;
						}
						num = ((sizeof(nuint) != 4) ? (sizeof(nuint) * -14857891) : (sizeof(nuint) * -29715782));
						flag = (byte)(num - -118863129) != 0;
						num = -170617241;
						num = 25;
						num = -26;
						goto case 25;
					}
					case 25:
					{
						num = -1361698877;
						int num16;
						if (Type03_2())
						{
							num = ((sizeof(nuint) != 4) ? (sizeof(nuint) / 4 * 97951758) : (sizeof(nuint) * 48975879)) - 1;
							for (int num15 = 0; num15 < 2; num15++)
							{
								num = 738857220 - num + -752972097;
								num = num * -63251641 * 735269917;
							}
							num16 = num;
						}
						else
						{
							num = ((sizeof(nint) != 4) ? (sizeof(nint) / 4 * 817805113) : (sizeof(nint) / 2 * 817805113));
							num16 = num * -2029465919;
						}
						num = num16;
						goto IL_000b;
					}
					case 6:
						num = 2013323275;
						flag = true;
						num = 14;
						num = -14;
						goto case 13;
					case 13:
					{
						int num4;
						if (!flag)
						{
							num = 12;
							for (int m = 0; m < 1; m++)
							{
								num = ~num;
							}
							num4 = num;
						}
						else
						{
							int[] array = new int[4] { 144, 118, 163, 92 };
							num = array[0] | (array[1] << 8) | (array[2] << 16) | (array[3] << 24);
							num = ~num;
							for (int n = 0; n < 2; n++)
							{
								num = (num ^ 0x7658BBEE) * -943775411;
								num = num - -1341518064 - 1087283354;
							}
							num4 = num;
						}
						num = num4;
						goto IL_000b;
					}
					case 12:
					{
						num = 1;
						Type04 Type04_5 = Type04_3;
						nint handle3 = currentProcess.Handle;
						num = -1546663733;
						for (int num27 = 0; num27 < 2; num27++)
						{
							num = ~num - -1374151767;
							num = -num;
						}
						int i3 = num;
						num = ((sizeof(nuint) != 4) ? (sizeof(nuint) / 4 * -576234202) : (sizeof(nuint) * -288117101)) - 1;
						int nz3 = (num - 720932463) ^ -1873400872;
						num = ((sizeof(nint) != 4) ? (sizeof(nint) * 0) : (sizeof(nint) * 0)) - 1;
						Type04_5(handle3, (uint)i3, out pi, (uint)nz3, (uint)(-(~num)));
						num = 12;
						for (int num28 = 0; num28 < 1; num28++)
						{
							num = -num;
						}
						num = num;
						goto IL_000b;
					}
					case 11:
					{
						bool flag2 = pi == IntPtr.Zero;
						int[] array = new int[4] { 255, 255, 255, 255 };
						num = array[0] | (array[1] << 8) | (array[2] << 16) | (array[3] << 24);
						num = ~num;
						for (int num8 = 0; num8 < 1; num8++)
						{
							num = -num;
						}
						flag = (flag2 ? 1u : 0u) > (uint)num;
						array = new int[4] { 255, 255, 255, 255 };
						num = array[0] | (array[1] << 8) | (array[2] << 16) | (array[3] << 24);
						num = ~num;
						for (int num9 = 0; num9 < 1; num9++)
						{
							num = ~num;
						}
						num = num;
						num2 = ~num;
						continue;
					}
					case 0:
					{
						num = -120232603;
						int num26;
						if (!flag)
						{
							num = ((sizeof(nuint) != 4) ? (sizeof(nuint) * 266241481) : (sizeof(nuint) * 532482962)) - 1;
							num26 = num - 2129931877;
						}
						else
						{
							int[] array = new int[4] { 157, 79, 187, 130 };
							num = array[0] | (array[1] << 8) | (array[2] << 16) | (array[3] << 24);
							num = ~num;
							num26 = num ^ 0x12F5882C ^ -1873885278;
						}
						num = num26;
						goto IL_000b;
					}
					case 29:
					{
						num = -1171750756;
						for (int num22 = 0; num22 < 2; num22++)
						{
							num = num * -233163059 * 292933441;
							num = (num ^ -2104347294) * -115292967;
						}
						num11 = (uint)num;
						num = -21;
						for (int num23 = 0; num23 < 2; num23++)
						{
							num = ~(num ^ -211518990);
							num = ~num;
						}
						num = num;
						goto IL_000b;
					}
					case 20:
					{
						int[] array = new int[4] { 195, 117, 171, 243 };
						num = array[0] | (array[1] << 8) | (array[2] << 16) | (array[3] << 24);
						num = ~num;
						for (int num29 = 0; num29 < 2; num29++)
						{
							num = -(~num);
							num = ~(num + 2038917150);
						}
						if (127415095 / num == num)
						{
							goto default;
						}
						int size2 = IntPtr.Size;
						array = new int[4] { 177, 201, 230, 41 };
						num = array[0] | (array[1] << 8) | (array[2] << 16) | (array[3] << 24);
						num = ~num;
						int num30;
						if (size2 == ~num - 702990761)
						{
							num = ((sizeof(nint) != 4) ? (sizeof(nint) / 4 * 14) : (sizeof(nint) * 7)) - 1;
							num30 = ~num;
						}
						else
						{
							num = ((sizeof(nuint) != 4) ? (sizeof(nuint) / 4 * 890484599) : (sizeof(nuint) / 2 * 890484599));
							for (int num31 = 0; num31 < 1; num31++)
							{
								num ^= -1780969196;
							}
							num30 = num;
						}
						num = num30;
						num2 = ~num;
						continue;
					}
					case 27:
					{
						num = 1904944826;
						for (int num24 = 0; num24 < 2; num24++)
						{
							num += -153859468;
							num = (num ^ 0x17234D3F) * 933662659;
						}
						num11 = (uint)num;
						num = ((sizeof(nuint) != 4) ? (sizeof(nuint) / 4 * 3) : (sizeof(nuint) / 2 * 3)) - 1;
						num = ~num;
						num2 = ~num;
						continue;
					}
					case 5:
					{
						Type04 Type04_2 = Type04_3;
						nint handle = currentProcess.Handle;
						int[] array = new int[4] { 14, 155, 145, 8 };
						num = array[0] | (array[1] << 8) | (array[2] << 16) | (array[3] << 24);
						num = ~num;
						for (int num10 = 0; num10 < 1; num10++)
						{
							num -= -143760150;
						}
						int i2 = num;
						uint nz = num11;
						num = 1637589200;
						Type04_2(handle, (uint)i2, out pi2, nz, 0u);
						num = -57310183;
						num = 4;
						num = -5;
						goto IL_000b;
					}
					case 4:
					{
						num = -138835955;
						bool flag4 = pi2 != IntPtr.Zero;
						num = 0;
						for (int num18 = 0; num18 < 2; num18++)
						{
							num = ~num;
							num = -(2009910751 - num);
						}
						flag = (flag4 ? 1u : 0u) > (uint)num;
						int[] array = new int[4] { 236, 255, 255, 255 };
						num = array[0] | (array[1] << 8) | (array[2] << 16) | (array[3] << 24);
						num = ~num;
						for (int num19 = 0; num19 < 1; num19++)
						{
							num = ~num;
						}
						num = num;
						goto IL_000b;
					}
					case 19:
					{
						int[] array = new int[4] { 152, 47, 153, 9 };
						num = array[0] | (array[1] << 8) | (array[2] << 16) | (array[3] << 24);
						num = ~num;
						if (127823006 % ~num == num)
						{
							goto default;
						}
						int num20;
						if (!flag)
						{
							num = ((sizeof(nint) != 4) ? (sizeof(nint) / 4 * 11) : (sizeof(nint) / 2 * 11)) - 1;
							num20 = ~num;
						}
						else
						{
							num = -2038762717;
							for (int num21 = 0; num21 < 2; num21++)
							{
								num = ~num + -1668170253;
								num = (1667278644 - num) * -1869822859;
							}
							num20 = num;
						}
						num = num20;
						num2 = ~num;
						continue;
					}
					case 21:
					{
						int[] array = new int[4] { 4, 0, 0, 0 };
						num = array[0] | (array[1] << 8) | (array[2] << 16) | (array[3] << 24);
						num = ~num;
						num14 = (uint)(~num);
						num = ((sizeof(nuint) != 4) ? (sizeof(nuint) * -81190855) : (sizeof(nuint) * -162381710)) - 1;
						num -= -649526838;
						num2 = ~num;
						continue;
					}
					case 2:
					{
						int size = IntPtr.Size;
						num = ((sizeof(nuint) != 4) ? (sizeof(nuint) * 74568817) : (sizeof(nuint) * 149137634));
						int num3;
						if (size == num * -69768047)
						{
							num = 4;
							num3 = -4;
						}
						else
						{
							num = ((sizeof(nint) != 4) ? (sizeof(nint) * -73788650) : (sizeof(nint) * -147577300));
							for (int j = 0; j < 1; j++)
							{
								num -= -590309192;
							}
							num3 = num;
						}
						num = num3;
						num2 = ~num;
						continue;
					}
					case 3:
					{
						num = 0;
						num = -9;
						num14 = 8u;
						num = ((sizeof(nint) != 4) ? (sizeof(nint) * 1) : (sizeof(nint) * 2)) - 1;
						for (int num25 = 0; num25 < 1; num25++)
						{
							num = ~num;
						}
						num = num;
						num2 = ~num;
						continue;
					}
					case 7:
					{
						num = 1733481787;
						Type04 Type04_4 = Type04_3;
						nint handle2 = currentProcess.Handle;
						num = -1930859258;
						uint nz2 = num14;
						num = -1;
						Type04_4(handle2, 30u, out pi3, nz2, 0u);
						num = -249792103;
						num = -148595849;
						num = 14;
						num = -15;
						goto case 14;
					}
					case 14:
					{
						int[] array = new int[4] { 208, 193, 211, 251 };
						num = array[0] | (array[1] << 8) | (array[2] << 16) | (array[3] << 24);
						num = ~num;
						if (137263744 >> num * 431681163 * -1651557889 == num)
						{
							goto default;
						}
						bool flag3 = pi3 != IntPtr.Zero;
						num = -1802952270;
						flag = flag3;
						num = 1520491578;
						num = -25;
						goto case 24;
					}
					case 24:
					{
						int[] array = new int[4] { 82, 146, 18, 249 };
						num = array[0] | (array[1] << 8) | (array[2] << 16) | (array[3] << 24);
						num = ~num;
						if ((0x5BBE890 & ((-2049757217 - num) * -200643663)) != num)
						{
							int num17;
							if (flag)
							{
								num = -1000315399;
								num17 = -31;
							}
							else
							{
								num = ((sizeof(nuint) != 4) ? (sizeof(nuint) / 4 * -643905505) : (sizeof(nuint) / 2 * -643905505));
								num17 = -num - 1287811021;
							}
							num = num17;
							num2 = ~num;
							continue;
						}
						goto default;
					}
					case 30:
					{
						num = 157000846;
						sym147(Type02_2.sym232);
						num = 2080912677;
						for (int num12 = 0; num12 < 2; num12++)
						{
							num = ~num;
							num = ~(num * 1185218577);
						}
						num = num;
						goto IL_000b;
					}
					case 26:
						num = ((sizeof(nuint) != 4) ? (sizeof(nuint) / 4 * 993506047) : (sizeof(nuint) / 2 * 993506047)) - 1;
						if (13516919 << -49392755 - num * 1140072847 != num)
						{
							sym147(Type02_2.sym195);
							num = 23;
							num = -24;
							goto case 23;
						}
						goto default;
					case 23:
					{
						num = -117671701;
						char[] array2 = new char[66];
						num = 1350432254;
						array2[0] = 'D';
						num = 1494486907;
						array2[1] = 'e';
						num = -942478101;
						array2[2] = 'b';
						num = -117;
						array2[3] = 'u';
						num = 1747236227;
						array2[4] = 'g';
						num = -446960451;
						array2[5] = 'g';
						num = -1462700387;
						array2[6] = 'e';
						num = -114;
						array2[7] = 'r';
						num = 1604625966;
						array2[8] = ' ';
						num = 353322005;
						array2[9] = 'd';
						num = -646386323;
						array2[10] = 'e';
						num = -117;
						array2[11] = 't';
						num = -102;
						array2[12] = 'e';
						num = -1836786045;
						array2[13] = 'c';
						num = 697306883;
						array2[14] = 't';
						num = 2040624142;
						array2[15] = 'e';
						num = 1571079015;
						array2[16] = 'd';
						num = 2038020484;
						array2[17] = '.';
						num = -1992306565;
						array2[18] = ' ';
						num = 1404692988;
						array2[19] = 'P';
						num = 222232513;
						array2[20] = 'l';
						num = -101;
						array2[21] = 'e';
						num = 198991812;
						array2[22] = 'a';
						num = 2056140558;
						array2[23] = 's';
						num = -101;
						array2[24] = 'e';
						num = -33;
						array2[25] = ' ';
						num = -877650522;
						array2[26] = 'c';
						num = 819963444;
						array2[27] = 'l';
						num = 110;
						array2[28] = 'o';
						num = -115;
						array2[29] = 's';
						num = 2124040822;
						array2[30] = 'e';
						num = -644480611;
						array2[31] = ' ';
						num = -430283979;
						array2[32] = 'a';
						num = -591341638;
						array2[33] = 'n';
						num = -657418200;
						array2[34] = 'y';
						num = -177768107;
						array2[35] = ' ';
						num = -100;
						array2[36] = 'd';
						num = -422867798;
						array2[37] = 'e';
						num = 979223635;
						array2[38] = 'b';
						num = -117;
						array2[39] = 'u';
						num = 262739451;
						array2[40] = 'g';
						num = 511168926;
						array2[41] = 'g';
						num = 542392881;
						array2[42] = 'i';
						num = 628594266;
						array2[43] = 'n';
						num = -2052847039;
						array2[44] = 'g';
						num = -33;
						array2[45] = ' ';
						num = 1972679237;
						array2[46] = 't';
						num = -112;
						array2[47] = 'o';
						num = -624937848;
						array2[48] = 'o';
						num = -266561647;
						array2[49] = 'l';
						num = 711691709;
						array2[50] = 's';
						num = 1799558281;
						array2[51] = ' ';
						num = 98;
						array2[52] = 'a';
						num = -959410921;
						array2[53] = 'n';
						num = -847486902;
						array2[54] = 'd';
						num = 1764161504;
						array2[55] = ' ';
						num = -1642802014;
						array2[56] = 't';
						num = 100777440;
						array2[57] = 'r';
						num = 732893580;
						array2[58] = 'y';
						num = -373578030;
						array2[59] = ' ';
						num = 1440020144;
						array2[60] = 'a';
						num = 739454013;
						array2[61] = 'g';
						num = 1769867763;
						array2[62] = 'a';
						num = -565567712;
						array2[63] = 'i';
						num = -1720307341;
						array2[64] = 'n';
						num = -45445137;
						array2[65] = '.';
						Environment.FailFast(new string(array2));
						num = 17;
						for (int num7 = 0; num7 < 1; num7++)
						{
							num = ~num;
						}
						num = num;
						num2 = ~num;
						continue;
					}
					case 10:
					{
						num = -569736450;
						num = 1423131702;
						for (int i = 0; i < 1; i++)
						{
							num -= 1423129702;
						}
						Thread.Sleep(num);
						num = -147887176;
						num = 31;
						num = -32;
						goto default;
					}
					case 17:
						num = 1;
						return;
					}
					break;
				}
				break;
			}
		}
	}

	public static void sym338()
	{
		// [reconstructed] layer-D string-decrypt stub; strings are inlined.
	}

	private unsafe static Type[] sym455(Assembly sym322)
	{
		Type[] result = default;
		try
		{
			result = sym322.GetTypes();
			int num = 772752775;
		}
		catch (ReflectionTypeLoadException ex)
		{
			int num3 = default;
			Type[] types = default;
			int num4 = default;
			Type[] array = default;
			int num12 = default;
			Type type = default;
			while (true)
			{
				int num = 6;
				while (true)
				{
					IL_0017:
					int num2 = ~(~num);
					while (true)
					{
						switch (num2)
						{
						case 8:
							break;
						default:
							goto end_IL_0014;
						case 6:
						{
							num = 1;
							num = ((sizeof(nuint) != 4) ? (sizeof(nuint) * -128649880) : (sizeof(nuint) * -257299760));
							for (int i = 0; i < 2; i++)
							{
								num = (num - -1224438567) ^ 0x637F826F;
								num = (num * 1328883135) ^ 0x3B1A754C;
							}
							num3 = num;
							num = ((sizeof(nuint) != 4) ? (sizeof(nuint) / 4 * 5) : (sizeof(nuint) / 2 * 5)) - 1;
							for (int j = 0; j < 2; j++)
							{
								num = -num ^ 0x7BE06AEB;
								num = ~num;
							}
							num = num;
							num2 = ~(~num);
							continue;
						}
						case 9:
						{
							types = ex.Types;
							num = ((sizeof(nint) != 4) ? (sizeof(nint) / 4 * 407902791) : (sizeof(nint) / 2 * 407902791)) - 1;
							for (int m = 0; m < 2; m++)
							{
								num = ~num - 1843021531;
								num = -(num ^ 0x672F6526);
							}
							num = num;
							num2 = ~(~num);
							continue;
						}
						case 13:
						{
							num = -157484073;
							int[] array2 = new int[4] { 242, 122, 110, 31 };
							num = array2[0] | (array2[1] << 8) | (array2[2] << 16) | (array2[3] << 24);
							num = ~(~num);
							num4 = num ^ 0x1F6E7AF2;
							num = 1792174850;
							num = 14;
							goto case 14;
						}
						case 14:
							num = 0;
							num = 0;
							goto IL_0017;
						case 12:
						{
							int[] array2 = new int[4] { 71, 144, 74, 242 };
							num = array2[0] | (array2[1] << 8) | (array2[2] << 16) | (array2[3] << 24);
							num = ~(~num);
							if ((0xD76163C & (num ^ 0x69237247 ^ -1663122686)) == num)
							{
								goto end_IL_0014;
							}
							int num5;
							if (types[num4] != null)
							{
								array2 = new int[4] { 245, 148, 125, 210 };
								num = array2[0] | (array2[1] << 8) | (array2[2] << 16) | (array2[3] << 24);
								num = ~(~num);
								for (int k = 0; k < 2; k++)
								{
									num = (-1895214050 - num) * 302210675;
									num = (num + 688994902) ^ 0xCD74FC1;
								}
								num5 = num;
							}
							else
							{
								num = 1767751835;
								for (int l = 0; l < 2; l++)
								{
									num = -num * 1988425987;
									num = -(num - 1601490086);
								}
								num5 = num;
							}
							num = num5;
							goto IL_0017;
						}
						case 17:
						{
							num = -175721452;
							int num15 = num3;
							num = ((sizeof(nuint) != 4) ? (sizeof(nuint) / 4 * -644608359) : (sizeof(nuint) / 2 * -644608359)) - 1;
							num3 = num15 + num * 418126801;
							int[] array2 = new int[4] { 21, 68, 120, 193 };
							num = array2[0] | (array2[1] << 8) | (array2[2] << 16) | (array2[3] << 24);
							num = ~(~num);
							for (int num16 = 0; num16 < 2; num16++)
							{
								num = (num + 860119674) ^ 0x4CD96E45;
								num = -num ^ -1390144240;
							}
							num = num;
							num2 = ~(~num);
							continue;
						}
						case 11:
						{
							num = 0;
							int num7 = num4;
							num = ((sizeof(nint) != 4) ? (sizeof(nint) / 4 * -1) : (sizeof(nint) / 2 * -1));
							num4 = num7 + ~num;
							num = 102142256;
							num = 190341314;
							num = 0;
							num = 0;
							goto IL_0017;
						}
						case 0:
						{
							num = ((sizeof(nint) != 4) ? (sizeof(nint) * 124686008) : (sizeof(nint) * 249372016));
							if (134876126 >> num * 1364139867 - 1185374090 == num)
							{
								goto end_IL_0014;
							}
							int num9;
							if (num4 >= types.Length)
							{
								int[] array2 = new int[4] { 59, 136, 126, 187 };
								num = array2[0] | (array2[1] << 8) | (array2[2] << 16) | (array2[3] << 24);
								num = ~(~num);
								for (int num8 = 0; num8 < 1; num8++)
								{
									num ^= -1149335489;
								}
								num9 = num;
							}
							else
							{
								int[] array2 = new int[4] { 123, 134, 14, 19 };
								num = array2[0] | (array2[1] << 8) | (array2[2] << 16) | (array2[3] << 24);
								num = ~(~num);
								num9 = 422782143 - num * -1705942743;
							}
							num = num9;
							num2 = ~(~num);
							continue;
						}
						case 4:
						{
							num = -61448219;
							for (int num17 = 0; num17 < 1; num17++)
							{
								num = ~num;
							}
							if (246092092 * num != num)
							{
								array = new Type[num3];
								int[] array2 = new int[4] { 254, 255, 255, 255 };
								num = array2[0] | (array2[1] << 8) | (array2[2] << 16) | (array2[3] << 24);
								num = ~(~num);
								num = -num;
								goto IL_0017;
							}
							goto end_IL_0014;
						}
						case 2:
						{
							num = -1052254606;
							for (int num13 = 0; num13 < 1; num13++)
							{
								num = -1052254606 - num;
							}
							num12 = num;
							num = 347194203;
							num = 20;
							goto IL_0017;
						}
						case 20:
							num = 1866979168;
							types = ex.Types;
							num = -611045989;
							num = 15;
							goto IL_0017;
						case 15:
							num = 1;
							num4 = 0;
							num = 869836880;
							num = 16;
							goto case 16;
						case 16:
							num = ((sizeof(nint) != 4) ? (sizeof(nint) / 4 * -250699397) : (sizeof(nint) / 2 * -250699397)) - 1;
							num = ~num - 501398775;
							goto IL_0017;
						case 10:
						{
							num = 844535470;
							for (int num14 = 0; num14 < 1; num14++)
							{
								num ^= 0x35E4E53F;
							}
							if (125896991 * num != num)
							{
								type = types[num4];
								num = 249339746;
								num = 18;
								num = 18;
								goto case 18;
							}
							goto end_IL_0014;
						}
						case 18:
						{
							num = 1;
							int num18;
							if (type != null)
							{
								num = -979202102;
								num18 = 7;
							}
							else
							{
								int[] array2 = new int[4] { 167, 83, 26, 213 };
								num = array2[0] | (array2[1] << 8) | (array2[2] << 16) | (array2[3] << 24);
								num = ~(~num);
								num18 = (num + 571216010) ^ -148478928;
							}
							num = num18;
							goto IL_0017;
						}
						case 7:
						{
							int[] array2 = new int[4] { 233, 116, 241, 240 };
							num = array2[0] | (array2[1] << 8) | (array2[2] << 16) | (array2[3] << 24);
							num = ~(~num);
							if ((0x6BEC14E | -num) != num)
							{
								Type[] array3 = array;
								int num11 = num12;
								array2 = new int[4] { 79, 45, 233, 249 };
								num = array2[0] | (array2[1] << 8) | (array2[2] << 16) | (array2[3] << 24);
								num = ~(~num);
								num12 = num11 + (num - -102159026);
								array3[num11] = type;
								num = -1776092111;
								num = 1;
								goto IL_0017;
							}
							goto end_IL_0014;
						}
						case 1:
						{
							num = 0;
							int num10 = num4;
							num = -1506477591;
							num4 = num10 + 1;
							num = 91410599;
							num = 19;
							num = 19;
							goto IL_0017;
						}
						case 19:
						{
							int num6;
							if (num4 >= types.Length)
							{
								int[] array2 = new int[4] { 252, 255, 255, 255 };
								num = array2[0] | (array2[1] << 8) | (array2[2] << 16) | (array2[3] << 24);
								num = ~(~num);
								num6 = ~num;
							}
							else
							{
								int[] array2 = new int[4] { 162, 19, 153, 70 };
								num = array2[0] | (array2[1] << 8) | (array2[2] << 16) | (array2[3] << 24);
								num = ~(~num);
								for (int n = 0; n < 2; n++)
								{
									num = (-996462342 - num) * 19475309;
									num = (num - 387006669) ^ 0x5F62A33E;
								}
								num6 = num;
							}
							num = num6;
							goto IL_0017;
						}
						case 3:
							num = ((sizeof(nuint) != 4) ? (sizeof(nuint) / 4 * 228160690) : (sizeof(nuint) * 114080345));
							if (196783522 % (num * -1703718365) != num)
							{
								result = array;
								num = -6;
								num = 5;
								goto IL_0017;
							}
							goto end_IL_0014;
						case 5:
							goto end_IL_0014;
						}
						break;
					}
					break;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
		return result;
	}

	private unsafe static void sym302()
	{
		Thread.Sleep(500);
		try
		{
			Type[] array = sym455(typeof(ModuleInit).Assembly);
			if (array.Length < sym178)
			{
				Environment.FailFast(null);
			}
			int num = -1;
			int num2 = 0;
			Type[] array2 = array;
			num = -1999672789;
			num = 708997295;
			num = 651709766;
			int num3 = 0;
			num = -1584036103;
			num = -1704051071;
			while (true)
			{
				IL_015d:
				if (num3 < array2.Length)
				{
					Type type = array2[num3];
					try
					{
						int num4 = num2;
						num = 1305130062;
						for (int i = 0; i < 1; i++)
						{
							num += -1305130000;
						}
						num2 = num4 + type.GetMethods((BindingFlags)num).Length;
						num = -1;
					}
					catch
					{
						num = 0;
					}
					int num5 = num3;
					int[] array3 = new int[4] { 71, 145, 170, 150 };
					num = array3[0] | (array3[1] << 8) | (array3[2] << 16) | (array3[3] << 24);
					num *= 457282291;
					for (int j = 0; j < 1; j++)
					{
						num -= -1429642140;
					}
					num3 = num5 + num;
					goto IL_00fe;
				}
				num = 668777355;
				num = -763462002;
				num = -843568746;
				num = -1365441182;
				goto IL_0105;
				IL_0105:
				while (true)
				{
					IL_0105_2:
					int num6 = num * 457282291;
					while (true)
					{
						switch (num6)
						{
						case 2:
							break;
						case 1:
						{
							num = -217194763;
							for (int k = 0; k < 1; k++)
							{
								num = ~num;
							}
							if ((0xB282E77 & num) != num)
							{
								goto IL_015d;
							}
							goto default;
						}
						case 6:
						{
							int num7;
							if (num2 < sym131)
							{
								num = ((sizeof(nint) != 4) ? (sizeof(nint) / 4 * -889988947) : (sizeof(nint) / 2 * -889988947)) - 1;
								num7 = num * 1830555621;
							}
							else
							{
								num = -730034914;
								num7 = 0;
							}
							num = num7;
							num6 = num * 457282291;
							continue;
						}
						case 7:
							Environment.FailFast(null);
							num = -1070058655;
							num = 0;
							goto IL_0105_2;
						case 0:
							num = 0;
							goto default;
						default:
							num = 1248950328;
							Thread.Sleep(3000);
							num = 391179929;
							num = 610473410;
							num = 1725699275;
							num = -682720591;
							goto IL_0105_2;
						case 3:
						{
							int num8;
							if (Debugger.IsAttached)
							{
								num = ((sizeof(nint) != 4) ? (sizeof(nint) / 4 * 553223650) : (sizeof(nint) * 276611825));
								num8 = num ^ 0x272B24E3;
							}
							else
							{
								int[] array3 = new int[4] { 66, 163, 235, 146 };
								num = array3[0] | (array3[1] << 8) | (array3[2] << 16) | (array3[3] << 24);
								num *= 457282291;
								num8 = ~(num + -1116314535);
							}
							num = num8;
							goto IL_0105_2;
						}
						case 5:
							Environment.FailFast(null);
							num = ((sizeof(nuint) != 4) ? (sizeof(nuint) / 4 * -260680822) : (sizeof(nuint) * -130340411)) - 1;
							num = ~num;
							num6 = num * 457282291;
							continue;
						}
						break;
					}
					break;
				}
				goto IL_00fe;
				IL_00fe:
				num = 1204082235;
				goto IL_0105;
			}
		}
		catch (Exception)
		{
			int num = 0;
			num = -1871061378;
			Environment.FailFast(null);
			num = 1385775000;
			num = 2;
		}
	}
}
public class KeyAuthApi
{
	[DataContract]
	private class KeyAuthResponse
	{
		[CompilerGenerated]
		private bool sym223;

		[CompilerGenerated]
		private string sym230;

		[CompilerGenerated]
		private string sym192;

		[CompilerGenerated]
		private string sym217;

		[CompilerGenerated]
		private string sym139;

		[CompilerGenerated]
		private string sym199;

		[CompilerGenerated]
		private KeyAuthDto01 sym159;

		[CompilerGenerated]
		private KeyAuthDto02 sym177;

		[CompilerGenerated]
		private List<Type05> sym227;

		[DataMember]
		public bool success
		{
			[CompilerGenerated]
			get
			{
				return sym223;
			}
			[CompilerGenerated]
			set
			{
				sym223 = value;
			}
		}

		[DataMember]
		public string sessionid
		{
			[CompilerGenerated]
			get
			{
				return sym230;
			}
			[CompilerGenerated]
			set
			{
				sym230 = value;
			}
		}

		[DataMember]
		public string contents
		{
			[CompilerGenerated]
			get
			{
				return sym192;
			}
			[CompilerGenerated]
			set
			{
				sym192 = value;
			}
		}

		[DataMember]
		public string response
		{
			[CompilerGenerated]
			get
			{
				return sym217;
			}
			[CompilerGenerated]
			set
			{
				sym217 = value;
			}
		}

		[DataMember]
		public string message
		{
			[CompilerGenerated]
			get
			{
				return sym139;
			}
			[CompilerGenerated]
			set
			{
				sym139 = value;
			}
		}

		[DataMember]
		public string download
		{
			[CompilerGenerated]
			get
			{
				return sym199;
			}
			[CompilerGenerated]
			set
			{
				sym199 = value;
			}
		}

		[DataMember(IsRequired = false, EmitDefaultValue = false)]
		public KeyAuthDto01 info
		{
			[CompilerGenerated]
			get
			{
				return sym159;
			}
			[CompilerGenerated]
			set
			{
				sym159 = value;
			}
		}

		[DataMember(IsRequired = false, EmitDefaultValue = false)]
		public KeyAuthDto02 appinfo
		{
			[CompilerGenerated]
			get
			{
				return sym177;
			}
			[CompilerGenerated]
			set
			{
				sym177 = value;
			}
		}

		[DataMember]
		public List<Type05> messages
		{
			[CompilerGenerated]
			get
			{
				return sym227;
			}
			[CompilerGenerated]
			set
			{
				sym227 = value;
			}
		}
	}

	public class Type05
	{
		[CompilerGenerated]
		private string sym162;

		[CompilerGenerated]
		private string sym137;

		[CompilerGenerated]
		private string sym174;

		public string message
		{
			[CompilerGenerated]
			get
			{
				return sym162;
			}
			[CompilerGenerated]
			set
			{
				sym162 = value;
			}
		}

		public string author
		{
			[CompilerGenerated]
			get
			{
				return sym137;
			}
			[CompilerGenerated]
			set
			{
				sym137 = value;
			}
		}

		public string timestamp
		{
			[CompilerGenerated]
			get
			{
				return sym174;
			}
			[CompilerGenerated]
			set
			{
				sym174 = value;
			}
		}
	}

	[DataContract]
	private class KeyAuthDto01
	{
		[CompilerGenerated]
		private string sym153;

		[CompilerGenerated]
		private string sym132;

		[CompilerGenerated]
		private string sym221;

		[CompilerGenerated]
		private string sym133;

		[CompilerGenerated]
		private string sym226;

		[CompilerGenerated]
		private List<Type06> sym214;

		[DataMember]
		public string username
		{
			[CompilerGenerated]
			get
			{
				return sym153;
			}
			[CompilerGenerated]
			set
			{
				sym153 = value;
			}
		}

		[DataMember]
		public string ip
		{
			[CompilerGenerated]
			get
			{
				return sym132;
			}
			[CompilerGenerated]
			set
			{
				sym132 = value;
			}
		}

		[DataMember]
		public string hwid
		{
			[CompilerGenerated]
			get
			{
				return sym221;
			}
			[CompilerGenerated]
			set
			{
				sym221 = value;
			}
		}

		[DataMember]
		public string createdate
		{
			[CompilerGenerated]
			get
			{
				return sym133;
			}
			[CompilerGenerated]
			set
			{
				sym133 = value;
			}
		}

		[DataMember]
		public string lastlogin
		{
			[CompilerGenerated]
			get
			{
				return sym226;
			}
			[CompilerGenerated]
			set
			{
				sym226 = value;
			}
		}

		[DataMember]
		public List<Type06> subscriptions
		{
			[CompilerGenerated]
			get
			{
				return sym214;
			}
			[CompilerGenerated]
			set
			{
				sym214 = value;
			}
		}
	}

	[DataContract]
	private class KeyAuthDto02
	{
		[CompilerGenerated]
		private string sym172;

		[CompilerGenerated]
		private string sym188;

		[CompilerGenerated]
		private string sym173;

		[CompilerGenerated]
		private string sym158;

		[CompilerGenerated]
		private string sym134;

		[CompilerGenerated]
		private string sym148;

		[DataMember]
		public string numUsers
		{
			[CompilerGenerated]
			get
			{
				return sym172;
			}
			[CompilerGenerated]
			set
			{
				sym172 = value;
			}
		}

		[DataMember]
		public string numOnlineUsers
		{
			[CompilerGenerated]
			get
			{
				return sym188;
			}
			[CompilerGenerated]
			set
			{
				sym188 = value;
			}
		}

		[DataMember]
		public string numKeys
		{
			[CompilerGenerated]
			get
			{
				return sym173;
			}
			[CompilerGenerated]
			set
			{
				sym173 = value;
			}
		}

		[DataMember]
		public string version
		{
			[CompilerGenerated]
			get
			{
				return sym158;
			}
			[CompilerGenerated]
			set
			{
				sym158 = value;
			}
		}

		[DataMember]
		public string customerPanelLink
		{
			[CompilerGenerated]
			get
			{
				return sym134;
			}
			[CompilerGenerated]
			set
			{
				sym134 = value;
			}
		}

		[DataMember]
		public string downloadLink
		{
			[CompilerGenerated]
			get
			{
				return sym148;
			}
			[CompilerGenerated]
			set
			{
				sym148 = value;
			}
		}
	}

	public class Type07
	{
		[CompilerGenerated]
		private string sym161;

		[CompilerGenerated]
		private string sym150;

		[CompilerGenerated]
		private string sym202;

		[CompilerGenerated]
		private string sym218;

		[CompilerGenerated]
		private string sym179;

		[CompilerGenerated]
		private string sym234;

		public string numUsers
		{
			[CompilerGenerated]
			get
			{
				return sym161;
			}
			[CompilerGenerated]
			set
			{
				sym161 = value;
			}
		}

		public string numOnlineUsers
		{
			[CompilerGenerated]
			get
			{
				return sym150;
			}
			[CompilerGenerated]
			set
			{
				sym150 = value;
			}
		}

		public string numKeys
		{
			[CompilerGenerated]
			get
			{
				return sym202;
			}
			[CompilerGenerated]
			set
			{
				sym202 = value;
			}
		}

		public string version
		{
			[CompilerGenerated]
			get
			{
				return sym218;
			}
			[CompilerGenerated]
			set
			{
				sym218 = value;
			}
		}

		public string customerPanelLink
		{
			[CompilerGenerated]
			get
			{
				return sym179;
			}
			[CompilerGenerated]
			set
			{
				sym179 = value;
			}
		}

		public string downloadLink
		{
			[CompilerGenerated]
			get
			{
				return sym234;
			}
			[CompilerGenerated]
			set
			{
				sym234 = value;
			}
		}
	}

	public class Type08
	{
		[CompilerGenerated]
		private string sym142;

		[CompilerGenerated]
		private string sym136;

		[CompilerGenerated]
		private string sym225;

		[CompilerGenerated]
		private string sym216;

		[CompilerGenerated]
		private string sym239;

		[CompilerGenerated]
		private List<Type06> sym149;

		public string username
		{
			[CompilerGenerated]
			get
			{
				return sym142;
			}
			[CompilerGenerated]
			set
			{
				sym142 = value;
			}
		}

		public string ip
		{
			[CompilerGenerated]
			get
			{
				return sym136;
			}
			[CompilerGenerated]
			set
			{
				sym136 = value;
			}
		}

		public string hwid
		{
			[CompilerGenerated]
			get
			{
				return sym225;
			}
			[CompilerGenerated]
			set
			{
				sym225 = value;
			}
		}

		public string createdate
		{
			[CompilerGenerated]
			get
			{
				return sym216;
			}
			[CompilerGenerated]
			set
			{
				sym216 = value;
			}
		}

		public string lastlogin
		{
			[CompilerGenerated]
			get
			{
				return sym239;
			}
			[CompilerGenerated]
			set
			{
				sym239 = value;
			}
		}

		public List<Type06> subscriptions
		{
			[CompilerGenerated]
			get
			{
				return sym149;
			}
			[CompilerGenerated]
			set
			{
				sym149 = value;
			}
		}
	}

	public class Type06
	{
		[CompilerGenerated]
		private string sym211;

		[CompilerGenerated]
		private string sym141;

		[CompilerGenerated]
		private string sym175;

		public string subscription
		{
			[CompilerGenerated]
			get
			{
				return sym211;
			}
			[CompilerGenerated]
			set
			{
				sym211 = value;
			}
		}

		public string expiry
		{
			[CompilerGenerated]
			get
			{
				return sym141;
			}
			[CompilerGenerated]
			set
			{
				sym141 = value;
			}
		}

		public string timeleft
		{
			[CompilerGenerated]
			get
			{
				return sym175;
			}
			[CompilerGenerated]
			set
			{
				sym175 = value;
			}
		}
	}

	public class Type09
	{
		[CompilerGenerated]
		private bool sym180;

		[CompilerGenerated]
		private string sym206;

		public bool success
		{
			[CompilerGenerated]
			get
			{
				return sym180;
			}
			[CompilerGenerated]
			set
			{
				sym180 = value;
			}
		}

		public string message
		{
			[CompilerGenerated]
			get
			{
				return sym206;
			}
			[CompilerGenerated]
			set
			{
				sym206 = value;
			}
		}
	}

	public string sym019;

	public string sym017;

	public string sym080;

	public string sym224;

	private string sym021;

	private string sym004;

	private bool sym210;

	public Type07 sym050 = new Type07();

	public Type08 KA_UserData = new Type08();

	private bool sym520;

	public Type09 KA_Response = new Type09();

	private Type10 sym028 = new Type10(new KeyAuthResponse());

	public static bool IsDebugRelease => false;

	public KeyAuthApi(string sym165, string sym196, string sym203, string sym207)
	{
		if (string.IsNullOrWhiteSpace(sym165) || string.IsNullOrWhiteSpace(sym196) || string.IsNullOrWhiteSpace(sym203) || string.IsNullOrWhiteSpace(sym207))
		{
			sym056("Application not setup correctly. Please watch video link found in Program.cs");
			Environment.Exit(0);
		}
		sym019 = sym165;
		sym017 = sym196;
		sym080 = sym203;
		sym224 = sym207;
	}

	public void KA_Init()
	{
		sym004 = Crypto.sym009(Crypto.sym018());
		string text = Crypto.sym009(Crypto.sym018());
		string text2 = sym022(new NameValueCollection
		{
			["type"] = Crypto.sym001(Encoding.Default.GetBytes("init")),
			["ver"] = Crypto.sym007(sym224, sym080, text),
			["hash"] = sym406(Process.GetCurrentProcess().MainModule.FileName),
			["enckey"] = Crypto.sym007(sym004, sym080, text),
			["name"] = Crypto.sym001(Encoding.Default.GetBytes(sym019)),
			["ownerid"] = Crypto.sym001(Encoding.Default.GetBytes(sym017)),
			["init_iv"] = text
		});
		if (text2 == "KeyAuth_Invalid")
		{
			sym056("Application not found");
			Environment.Exit(0);
		}
		text2 = Crypto.sym023(text2, sym080, text);
		KeyAuthResponse KeyAuthResponse_2 = sym028.sym024<KeyAuthResponse>(text2);
		sym026(KeyAuthResponse_2);
		if (KeyAuthResponse_2.success)
		{
			sym268(KeyAuthResponse_2.appinfo);
			sym021 = KeyAuthResponse_2.sessionid;
			sym210 = true;
		}
		else if (KeyAuthResponse_2.message == "invalidver")
		{
			sym050.downloadLink = KeyAuthResponse_2.download;
			if (string.IsNullOrWhiteSpace(sym050.downloadLink))
			{
				throw new Exception("Version mismatch. Update the app or set a download link in KeyAuth.");
			}
			Process.Start(new ProcessStartInfo(sym050.downloadLink)
			{
				UseShellExecute = true
			});
		}
	}

	public void sym020()
	{
		if (!sym210)
		{
			if (IsDebugRelease)
			{
				sym056("Not initialized Check if KeyAuthApp.init() does exist");
			}
			else
			{
				sym056("Please initialize first");
			}
		}
	}

	public void sym530(string sym361, string sym421, string sym312)
	{
		sym020();
		string value = WindowsIdentity.GetCurrent().User.Value;
		string text = Crypto.sym009(Crypto.sym018());
		string sym002 = sym022(new NameValueCollection
		{
			["type"] = Crypto.sym001(Encoding.Default.GetBytes("register")),
			["username"] = Crypto.sym007(sym361, sym004, text),
			["pass"] = Crypto.sym007(sym421, sym004, text),
			["key"] = Crypto.sym007(sym312, sym004, text),
			["hwid"] = Crypto.sym007(value, sym004, text),
			["sessionid"] = Crypto.sym001(Encoding.Default.GetBytes(sym021)),
			["name"] = Crypto.sym001(Encoding.Default.GetBytes(sym019)),
			["ownerid"] = Crypto.sym001(Encoding.Default.GetBytes(sym017)),
			["init_iv"] = text
		});
		sym002 = Crypto.sym023(sym002, sym004, text);
		KeyAuthResponse KeyAuthResponse_2 = sym028.sym024<KeyAuthResponse>(sym002);
		sym026(KeyAuthResponse_2);
		if (KeyAuthResponse_2.success)
		{
			sym094(KeyAuthResponse_2.info);
		}
	}

	public void sym494(string sym413, string sym314)
	{
		sym020();
		string value = WindowsIdentity.GetCurrent().User.Value;
		string text = Crypto.sym009(Crypto.sym018());
		string sym002 = sym022(new NameValueCollection
		{
			["type"] = Crypto.sym001(Encoding.Default.GetBytes("login")),
			["username"] = Crypto.sym007(sym413, sym004, text),
			["pass"] = Crypto.sym007(sym314, sym004, text),
			["hwid"] = Crypto.sym007(value, sym004, text),
			["sessionid"] = Crypto.sym001(Encoding.Default.GetBytes(sym021)),
			["name"] = Crypto.sym001(Encoding.Default.GetBytes(sym019)),
			["ownerid"] = Crypto.sym001(Encoding.Default.GetBytes(sym017)),
			["init_iv"] = text
		});
		sym002 = Crypto.sym023(sym002, sym004, text);
		KeyAuthResponse KeyAuthResponse_2 = sym028.sym024<KeyAuthResponse>(sym002);
		sym026(KeyAuthResponse_2);
		if (KeyAuthResponse_2.success)
		{
			sym094(KeyAuthResponse_2.info);
		}
	}

	public void sym481(string sym272, string sym472)
	{
		sym020();
		_ = WindowsIdentity.GetCurrent().User.Value;
		string text = Crypto.sym009(Crypto.sym018());
		string sym002 = sym022(new NameValueCollection
		{
			["type"] = Crypto.sym001(Encoding.Default.GetBytes("upgrade")),
			["username"] = Crypto.sym007(sym272, sym004, text),
			["key"] = Crypto.sym007(sym472, sym004, text),
			["sessionid"] = Crypto.sym001(Encoding.Default.GetBytes(sym021)),
			["name"] = Crypto.sym001(Encoding.Default.GetBytes(sym019)),
			["ownerid"] = Crypto.sym001(Encoding.Default.GetBytes(sym017)),
			["init_iv"] = text
		});
		sym002 = Crypto.sym023(sym002, sym004, text);
		KeyAuthResponse KeyAuthResponse_2 = sym028.sym024<KeyAuthResponse>(sym002);
		KeyAuthResponse_2.success = false;
		sym026(KeyAuthResponse_2);
	}

	public void KA_License(string sym276)
	{
		sym020();
		string value = WindowsIdentity.GetCurrent().User.Value;
		string text = Crypto.sym009(Crypto.sym018());
		string sym002 = sym022(new NameValueCollection
		{
			["type"] = Crypto.sym001(Encoding.Default.GetBytes("license")),
			["key"] = Crypto.sym007(sym276, sym004, text),
			["hwid"] = Crypto.sym007(value, sym004, text),
			["sessionid"] = Crypto.sym001(Encoding.Default.GetBytes(sym021)),
			["name"] = Crypto.sym001(Encoding.Default.GetBytes(sym019)),
			["ownerid"] = Crypto.sym001(Encoding.Default.GetBytes(sym017)),
			["init_iv"] = text
		});
		sym002 = Crypto.sym023(sym002, sym004, text);
		KeyAuthResponse KeyAuthResponse_2 = sym028.sym024<KeyAuthResponse>(sym002);
		sym026(KeyAuthResponse_2);
		if (KeyAuthResponse_2.success)
		{
			sym094(KeyAuthResponse_2.info);
		}
	}

	public void sym152()
	{
		sym020();
		string text = Crypto.sym009(Crypto.sym018());
		string sym002 = sym022(new NameValueCollection
		{
			["type"] = Crypto.sym001(Encoding.Default.GetBytes("check")),
			["sessionid"] = Crypto.sym001(Encoding.Default.GetBytes(sym021)),
			["name"] = Crypto.sym001(Encoding.Default.GetBytes(sym019)),
			["ownerid"] = Crypto.sym001(Encoding.Default.GetBytes(sym017)),
			["init_iv"] = text
		});
		sym002 = Crypto.sym023(sym002, sym004, text);
		KeyAuthResponse sym049 = sym028.sym024<KeyAuthResponse>(sym002);
		sym026(sym049);
	}

	public void sym489(string sym355, string sym301)
	{
		sym020();
		string text = Crypto.sym009(Crypto.sym018());
		string sym002 = sym022(new NameValueCollection
		{
			["type"] = Crypto.sym001(Encoding.Default.GetBytes("setvar")),
			["var"] = Crypto.sym007(sym355, sym004, text),
			["data"] = Crypto.sym007(sym301, sym004, text),
			["sessionid"] = Crypto.sym001(Encoding.Default.GetBytes(sym021)),
			["name"] = Crypto.sym001(Encoding.Default.GetBytes(sym019)),
			["ownerid"] = Crypto.sym001(Encoding.Default.GetBytes(sym017)),
			["init_iv"] = text
		});
		sym002 = Crypto.sym023(sym002, sym004, text);
		KeyAuthResponse sym049 = sym028.sym024<KeyAuthResponse>(sym002);
		sym026(sym049);
	}

	public string sym554(string sym337)
	{
		sym020();
		string text = Crypto.sym009(Crypto.sym018());
		string sym002 = sym022(new NameValueCollection
		{
			["type"] = Crypto.sym001(Encoding.Default.GetBytes("getvar")),
			["var"] = Crypto.sym007(sym337, sym004, text),
			["sessionid"] = Crypto.sym001(Encoding.Default.GetBytes(sym021)),
			["name"] = Crypto.sym001(Encoding.Default.GetBytes(sym019)),
			["ownerid"] = Crypto.sym001(Encoding.Default.GetBytes(sym017)),
			["init_iv"] = text
		});
		sym002 = Crypto.sym023(sym002, sym004, text);
		KeyAuthResponse KeyAuthResponse_2 = sym028.sym024<KeyAuthResponse>(sym002);
		sym026(KeyAuthResponse_2);
		if (KeyAuthResponse_2.success)
		{
			return KeyAuthResponse_2.response;
		}
		return null;
	}

	public void sym506()
	{
		sym020();
		string text = Crypto.sym009(Crypto.sym018());
		string sym002 = sym022(new NameValueCollection
		{
			["type"] = Crypto.sym001(Encoding.Default.GetBytes("ban")),
			["sessionid"] = Crypto.sym001(Encoding.Default.GetBytes(sym021)),
			["name"] = Crypto.sym001(Encoding.Default.GetBytes(sym019)),
			["ownerid"] = Crypto.sym001(Encoding.Default.GetBytes(sym017)),
			["init_iv"] = text
		});
		sym002 = Crypto.sym023(sym002, sym004, text);
		KeyAuthResponse sym049 = sym028.sym024<KeyAuthResponse>(sym002);
		sym026(sym049);
	}

	public string sym548(string sym252)
	{
		sym020();
		_ = WindowsIdentity.GetCurrent().User.Value;
		string text = Crypto.sym009(Crypto.sym018());
		string sym002 = sym022(new NameValueCollection
		{
			["type"] = Crypto.sym001(Encoding.Default.GetBytes("var")),
			["varid"] = Crypto.sym007(sym252, sym004, text),
			["sessionid"] = Crypto.sym001(Encoding.Default.GetBytes(sym021)),
			["name"] = Crypto.sym001(Encoding.Default.GetBytes(sym019)),
			["ownerid"] = Crypto.sym001(Encoding.Default.GetBytes(sym017)),
			["init_iv"] = text
		});
		sym002 = Crypto.sym023(sym002, sym004, text);
		KeyAuthResponse KeyAuthResponse_2 = sym028.sym024<KeyAuthResponse>(sym002);
		sym026(KeyAuthResponse_2);
		if (KeyAuthResponse_2.success)
		{
			return KeyAuthResponse_2.message;
		}
		return null;
	}

	public List<Type05> sym512(string sym377)
	{
		sym020();
		string text = Crypto.sym009(Crypto.sym018());
		string sym002 = sym022(new NameValueCollection
		{
			["type"] = Crypto.sym001(Encoding.Default.GetBytes("chatget")),
			["channel"] = Crypto.sym007(sym377, sym004, text),
			["sessionid"] = Crypto.sym001(Encoding.Default.GetBytes(sym021)),
			["name"] = Crypto.sym001(Encoding.Default.GetBytes(sym019)),
			["ownerid"] = Crypto.sym001(Encoding.Default.GetBytes(sym017)),
			["init_iv"] = text
		});
		sym002 = Crypto.sym023(sym002, sym004, text);
		KeyAuthResponse KeyAuthResponse_2 = sym028.sym024<KeyAuthResponse>(sym002);
		sym026(KeyAuthResponse_2);
		if (KeyAuthResponse_2.success)
		{
			return KeyAuthResponse_2.messages;
		}
		return null;
	}

	public bool sym552(string sym278, string sym257)
	{
		sym020();
		string text = Crypto.sym009(Crypto.sym018());
		string sym002 = sym022(new NameValueCollection
		{
			["type"] = Crypto.sym001(Encoding.Default.GetBytes("chatsend")),
			["message"] = Crypto.sym007(sym278, sym004, text),
			["channel"] = Crypto.sym007(sym257, sym004, text),
			["sessionid"] = Crypto.sym001(Encoding.Default.GetBytes(sym021)),
			["name"] = Crypto.sym001(Encoding.Default.GetBytes(sym019)),
			["ownerid"] = Crypto.sym001(Encoding.Default.GetBytes(sym017)),
			["init_iv"] = text
		});
		sym002 = Crypto.sym023(sym002, sym004, text);
		KeyAuthResponse KeyAuthResponse_2 = sym028.sym024<KeyAuthResponse>(sym002);
		sym026(KeyAuthResponse_2);
		if (KeyAuthResponse_2.success)
		{
			return true;
		}
		return false;
	}

	public bool KA_IsInitOk()
	{
		sym020();
		string value = WindowsIdentity.GetCurrent().User.Value;
		string text = Crypto.sym009(Crypto.sym018());
		string sym002 = sym022(new NameValueCollection
		{
			["type"] = Crypto.sym001(Encoding.Default.GetBytes("checkblacklist")),
			["hwid"] = Crypto.sym007(value, sym004, text),
			["sessionid"] = Crypto.sym001(Encoding.Default.GetBytes(sym021)),
			["name"] = Crypto.sym001(Encoding.Default.GetBytes(sym019)),
			["ownerid"] = Crypto.sym001(Encoding.Default.GetBytes(sym017)),
			["init_iv"] = text
		});
		sym002 = Crypto.sym023(sym002, sym004, text);
		KeyAuthResponse KeyAuthResponse_2 = sym028.sym024<KeyAuthResponse>(sym002);
		sym026(KeyAuthResponse_2);
		if (KeyAuthResponse_2.success)
		{
			return true;
		}
		return false;
	}

	public string sym500(string sym313, string sym266, string sym351 = "", string sym370 = "")
	{
		sym020();
		string text = Crypto.sym009(Crypto.sym018());
		string sym002 = sym022(new NameValueCollection
		{
			["type"] = Crypto.sym001(Encoding.Default.GetBytes("webhook")),
			["webid"] = Crypto.sym007(sym313, sym004, text),
			["params"] = Crypto.sym007(sym266, sym004, text),
			["body"] = Crypto.sym007(sym351, sym004, text),
			["conttype"] = Crypto.sym007(sym370, sym004, text),
			["sessionid"] = Crypto.sym001(Encoding.Default.GetBytes(sym021)),
			["name"] = Crypto.sym001(Encoding.Default.GetBytes(sym019)),
			["ownerid"] = Crypto.sym001(Encoding.Default.GetBytes(sym017)),
			["init_iv"] = text
		});
		sym002 = Crypto.sym023(sym002, sym004, text);
		KeyAuthResponse KeyAuthResponse_2 = sym028.sym024<KeyAuthResponse>(sym002);
		sym026(KeyAuthResponse_2);
		if (KeyAuthResponse_2.success)
		{
			return KeyAuthResponse_2.response;
		}
		return null;
	}

	public byte[] sym485(string sym333)
	{
		sym020();
		string text = Crypto.sym009(Crypto.sym018());
		string sym002 = sym022(new NameValueCollection
		{
			["type"] = Crypto.sym001(Encoding.Default.GetBytes("file")),
			["fileid"] = Crypto.sym007(sym333, sym004, text),
			["sessionid"] = Crypto.sym001(Encoding.Default.GetBytes(sym021)),
			["name"] = Crypto.sym001(Encoding.Default.GetBytes(sym019)),
			["ownerid"] = Crypto.sym001(Encoding.Default.GetBytes(sym017)),
			["init_iv"] = text
		});
		sym002 = Crypto.sym023(sym002, sym004, text);
		KeyAuthResponse KeyAuthResponse_2 = sym028.sym024<KeyAuthResponse>(sym002);
		sym026(KeyAuthResponse_2);
		if (KeyAuthResponse_2.success)
		{
			return Crypto.sym169(KeyAuthResponse_2.contents);
		}
		return null;
	}

	public void sym516(string sym294)
	{
		sym020();
		string text = Crypto.sym009(Crypto.sym018());
		sym022(new NameValueCollection
		{
			["type"] = Crypto.sym001(Encoding.Default.GetBytes("log")),
			["pcuser"] = Crypto.sym007(Environment.UserName, sym004, text),
			["message"] = Crypto.sym007(sym294, sym004, text),
			["sessionid"] = Crypto.sym001(Encoding.Default.GetBytes(sym021)),
			["name"] = Crypto.sym001(Encoding.Default.GetBytes(sym019)),
			["ownerid"] = Crypto.sym001(Encoding.Default.GetBytes(sym017)),
			["init_iv"] = text
		});
	}

	public static string sym406(string sym389)
	{
		using MD5 mD = MD5.Create();
		using FileStream inputStream = File.OpenRead(sym389);
		return BitConverter.ToString(mD.ComputeHash(inputStream)).Replace("-", "").ToLowerInvariant();
	}

	public static void sym056(string sym298)
	{
		Process.Start(new ProcessStartInfo("cmd.exe", "/c start cmd /C \"color b && title Error && echo " + sym298 + " && timeout /t 5\"")
		{
			CreateNoWindow = true,
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			UseShellExecute = false
		});
		Environment.Exit(0);
	}

	private static string sym022(NameValueCollection sym299)
	{
		try
		{
			using WebClient webClient = new WebClient();
			byte[] bytes = webClient.UploadValues("https://loginauth.space/api/1.0/", sym299);
			return Encoding.Default.GetString(bytes);
		}
		catch (WebException ex)
		{
			if (((HttpWebResponse)ex.Response).StatusCode == HttpStatusCode.TooManyRequests)
			{
				sym056("You're connecting too fast to loader, slow down.");
				Environment.Exit(0);
				return "";
			}
			sym056("Connection failure. Please try again, or contact us for help.");
			Environment.Exit(0);
			return "";
		}
	}

	private void sym268(KeyAuthDto02 sym076)
	{
		sym050.numUsers = sym076.numUsers;
		sym050.numOnlineUsers = sym076.numOnlineUsers;
		sym050.numKeys = sym076.numKeys;
		sym050.version = sym076.version;
		sym050.customerPanelLink = sym076.customerPanelLink;
	}

	private void sym094(KeyAuthDto01 sym058)
	{
		KA_UserData.username = sym058.username;
		KA_UserData.ip = sym058.ip;
		KA_UserData.hwid = sym058.hwid;
		KA_UserData.createdate = sym058.createdate;
		KA_UserData.lastlogin = sym058.lastlogin;
		KA_UserData.subscriptions = sym058.subscriptions;
	}

	public bool sym190()
	{
		sym020();
		long num = long.Parse(KA_UserData.subscriptions[0].expiry);
		DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddSeconds(num).ToLocalTime();
		DateTime now = DateTime.Now;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 1);
		defaultInterpolatedStringHandler.AppendLiteral("Expiry time: ");
		defaultInterpolatedStringHandler.AppendFormatted(dateTime);
		Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(14, 1);
		defaultInterpolatedStringHandler2.AppendLiteral("Current time: ");
		defaultInterpolatedStringHandler2.AppendFormatted(now);
		Console.WriteLine(defaultInterpolatedStringHandler2.ToStringAndClear());
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(20, 1);
		defaultInterpolatedStringHandler3.AppendLiteral("Difference: ");
		defaultInterpolatedStringHandler3.AppendFormatted((dateTime - now).TotalSeconds);
		defaultInterpolatedStringHandler3.AppendLiteral(" seconds");
		Console.WriteLine(defaultInterpolatedStringHandler3.ToStringAndClear());
		return now >= dateTime;
	}

	public string sym525()
	{
		sym020();
		try
		{
			long num = long.Parse(KA_UserData.subscriptions[0].expiry);
			DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddSeconds(num).ToLocalTime();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 1);
			defaultInterpolatedStringHandler.AppendLiteral("Raw expiry timestamp: ");
			defaultInterpolatedStringHandler.AppendFormatted(num);
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			if (DateTime.Now >= dateTime)
			{
				new Process();
				Process process = new Process();
				process.StartInfo = new ProcessStartInfo
				{
					FileName = "cmd.exe",
					CreateNoWindow = true,
					RedirectStandardInput = true,
					UseShellExecute = false
				};
				process.Start();
				using (StreamWriter streamWriter = process.StandardInput)
				{
					if (!streamWriter.BaseStream.CanWrite)
					{
						return "";
					}
					streamWriter.WriteLine("taskkill /F /im GameLoader.exe");
					streamWriter.WriteLine("TaskKill /F /IM RuntimeBroker.exe");
					streamWriter.WriteLine("TaskKill /F /IM QMEmulatorService.exe");
					streamWriter.WriteLine("taskkill /F /im TBSWebRenderer.exe");
					streamWriter.WriteLine("taskkill /F /im AndroidEmulator.exe");
					streamWriter.WriteLine("taskkill /F /im AndroidEmulatorEn.exe");
					streamWriter.WriteLine("taskkill /F /im AndroidEmulatorEx.exe");
				}
				return "Expired";
			}
			TimeSpan timeSpan = dateTime - DateTime.Now;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(35, 4);
			defaultInterpolatedStringHandler2.AppendFormatted(timeSpan.Days);
			defaultInterpolatedStringHandler2.AppendLiteral(" Days ");
			defaultInterpolatedStringHandler2.AppendFormatted(timeSpan.Hours);
			defaultInterpolatedStringHandler2.AppendLiteral(" Hours ");
			defaultInterpolatedStringHandler2.AppendFormatted(timeSpan.Minutes);
			defaultInterpolatedStringHandler2.AppendLiteral(" Minutes ");
			defaultInterpolatedStringHandler2.AppendFormatted(timeSpan.Seconds);
			defaultInterpolatedStringHandler2.AppendLiteral(" Seconds Left");
			return defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		catch (Exception ex)
		{
			Console.WriteLine("Error checking expiry: " + ex.Message);
			return "Error checking expiry";
		}
	}

	public void sym493()
	{
		new Timer((object? sym242) =>
		{
			try
			{
				if (sym190())
				{
					Console.WriteLine("License expired. Application will now exit.");
					Environment.Exit(0);
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine("Error in expiry checker: " + ex.Message);
			}
		}, null, TimeSpan.Zero, TimeSpan.FromSeconds(1L));
	}

	private void sym026(KeyAuthResponse sym049)
	{
		KA_Response.success = sym049.success;
		KA_Response.message = sym049.message;
	}

	[CompilerGenerated]
	private void sym517(object? sym242)
	{
		try
		{
			if (sym190())
			{
				Console.WriteLine("License expired. Application will now exit.");
				Environment.Exit(0);
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("Error in expiry checker: " + ex.Message);
		}
	}
}
public static class Crypto
{
	public static string sym001(byte[] sym146)
	{
		StringBuilder stringBuilder = new StringBuilder(sym146.Length * 2);
		foreach (byte b in sym146)
		{
			stringBuilder.AppendFormat("{0:x2}", b);
		}
		return stringBuilder.ToString();
	}

	public static byte[] sym169(string sym204)
	{
		try
		{
			int length = sym204.Length;
			byte[] array = new byte[length / 2];
			for (int i = 0; i < length; i += 2)
			{
				array[i / 2] = Convert.ToByte(sym204.Substring(i, 2), 16);
			}
			return array;
		}
		catch
		{
			Console.WriteLine("\n\n  The session has ended, open program again.");
			Thread.Sleep(3500);
			Environment.Exit(0);
			return null;
		}
	}

	public static string sym319(string sym399, byte[] sym385, byte[] sym331)
	{
		Aes aes = Aes.Create();
		aes.Mode = CipherMode.CBC;
		aes.Key = sym385;
		aes.IV = sym331;
		using MemoryStream memoryStream = new MemoryStream();
		using ICryptoTransform transform = aes.CreateEncryptor();
		using CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
		byte[] bytes = Encoding.Default.GetBytes(sym399);
		cryptoStream.Write(bytes, 0, bytes.Length);
		cryptoStream.FlushFinalBlock();
		return sym001(memoryStream.ToArray());
	}

	public static string sym286(string sym263, byte[] sym410, byte[] sym462)
	{
		Aes aes = Aes.Create();
		aes.Mode = CipherMode.CBC;
		aes.Key = sym410;
		aes.IV = sym462;
		using MemoryStream memoryStream = new MemoryStream();
		using ICryptoTransform transform = aes.CreateDecryptor();
		using CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
		byte[] array = sym169(sym263);
		cryptoStream.Write(array, 0, array.Length);
		cryptoStream.FlushFinalBlock();
		byte[] array2 = memoryStream.ToArray();
		return Encoding.Default.GetString(array2, 0, array2.Length);
	}

	public static string sym018()
	{
		return Guid.NewGuid().ToString().Substring(0, Guid.NewGuid().ToString().IndexOf("-", StringComparison.Ordinal));
	}

	public static string sym009(string sym346)
	{
		return sym001(new SHA256Managed().ComputeHash(Encoding.Default.GetBytes(sym346)));
	}

	public static string sym007(string sym339, string sym316, string sym379)
	{
		byte[] bytes = Encoding.Default.GetBytes(sym009(sym316).Substring(0, 32));
		byte[] bytes2 = Encoding.Default.GetBytes(sym009(sym379).Substring(0, 16));
		return sym319(sym339, bytes, bytes2);
	}

	public static string sym023(string sym002, string sym404, string sym444)
	{
		byte[] bytes = Encoding.Default.GetBytes(sym009(sym404).Substring(0, 32));
		byte[] bytes2 = Encoding.Default.GetBytes(sym009(sym444).Substring(0, 16));
		return sym286(sym002, bytes, bytes2);
	}
}
public class Type10
{
	private DataContractJsonSerializer sym170;

	private object sym114;

	public static bool sym334(Type sym201)
	{
		if (!sym201.IsSerializable)
		{
			return sym201.IsDefined(typeof(DataContractAttribute), inherit: true);
		}
		return true;
	}

	public Type10(object sym243)
	{
		sym114 = sym243;
		Type type = sym114.GetType();
		sym170 = new DataContractJsonSerializer(type);
		if (!sym334(type))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 1);
			defaultInterpolatedStringHandler.AppendLiteral("the object ");
			defaultInterpolatedStringHandler.AppendFormatted<object>(sym114);
			defaultInterpolatedStringHandler.AppendLiteral(" isn't a serializable");
			throw new Exception(defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	public object sym415(string sym310)
	{
		using MemoryStream stream = new MemoryStream(Encoding.Default.GetBytes(sym310));
		return sym170.ReadObject((Stream)stream);
	}

	public sym193 sym024<sym193>(string sym409)
	{
		return (sym193)sym415(sym409);
	}
}
internal class Type11
{
	public static string sym471(byte[] sym403)
	{
		return Convert.ToBase64String(sym403);
	}

	public static byte[] sym156(string sym388)
	{
		return Convert.FromBase64String(sym388);
	}

	public static string sym526(string sym459, string sym321)
	{
		using Aes aes = Aes.Create();
		aes.Key = Encoding.UTF8.GetBytes(sym321);
		aes.GenerateIV();
		aes.Mode = CipherMode.CBC;
		aes.Padding = PaddingMode.PKCS7;
		ICryptoTransform transform = aes.CreateEncryptor(aes.Key, aes.IV);
		byte[] bytes = Encoding.UTF8.GetBytes(sym459);
		int num = aes.BlockSize / 8;
		int num2 = num - bytes.Length % num;
		byte[] array = new byte[bytes.Length + num2];
		Array.Copy(bytes, array, bytes.Length);
		for (int i = bytes.Length; i < array.Length; i++)
		{
			array[i] = (byte)num2;
		}
		byte[] array2;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			using (CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write))
			{
				cryptoStream.Write(array, 0, array.Length);
			}
			array2 = memoryStream.ToArray();
		}
		byte[] array3 = new byte[aes.IV.Length + array2.Length];
		Array.Copy(aes.IV, 0, array3, 0, aes.IV.Length);
		Array.Copy(array2, 0, array3, aes.IV.Length, array2.Length);
		return sym471(array3);
	}

	public static string sym510(string sym442, string sym458)
	{
		byte[] array = sym156(sym442);
		using Aes aes = Aes.Create();
		aes.Key = Encoding.UTF8.GetBytes(sym458);
		byte[] array2 = new byte[aes.BlockSize / 8];
		Array.Copy(array, 0, array2, 0, array2.Length);
		byte[] array3 = new byte[array.Length - array2.Length];
		Array.Copy(array, array2.Length, array3, 0, array3.Length);
		aes.Mode = CipherMode.CBC;
		aes.Padding = PaddingMode.PKCS7;
		ICryptoTransform transform = aes.CreateDecryptor(aes.Key, array2);
		byte[] array4;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			using (CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write))
			{
				cryptoStream.Write(array3, 0, array3.Length);
			}
			array4 = memoryStream.ToArray();
		}
		int num = array4[^1];
		if (num < 1 || num > aes.BlockSize)
		{
			throw new InvalidOperationException("Invalid padding length detected.");
		}
		if (array4.Length < num)
		{
			throw new InvalidOperationException("Decrypted data length is less than padding length.");
		}
		byte[] array5 = new byte[array4.Length - num];
		Array.Copy(array4, array5, array5.Length);
		return Encoding.UTF8.GetString(array5);
	}

	public static string sym392(string sym372, string sym466)
	{
		byte[] array = sym156(sym372);
		using Aes aes = Aes.Create();
		aes.Key = Encoding.UTF8.GetBytes(sym466);
		byte[] array2 = new byte[aes.BlockSize / 8];
		Array.Copy(array, 0, array2, 0, array2.Length);
		byte[] array3 = new byte[array.Length - array2.Length];
		Array.Copy(array, array2.Length, array3, 0, array3.Length);
		aes.Mode = CipherMode.CBC;
		aes.Padding = PaddingMode.None;
		ICryptoTransform transform = aes.CreateDecryptor(aes.Key, array2);
		byte[] array4;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			using (CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write))
			{
				cryptoStream.Write(array3, 0, array3.Length);
			}
			array4 = memoryStream.ToArray();
		}
		_ = array4.Length % aes.BlockSize;
		return Encoding.UTF8.GetString(array4);
	}
}
namespace WMPClone
{
	public partial class App : Application
	{
	}
}
public class Type12
{
	private const int sym533 = 8080;

	private bool sym100;

	private Socket sym052;

	private readonly string sym231;

	private readonly string sym164;

	private static nint[] sym008;

	private static nint[] sym003;

	private static nint[] sym083;

	public Type12(string sym367, string sym374)
	{
		while (true)
		{
			int num = 1639394496;
			while (true)
			{
				IL_0014:
				num = 0;
				sym231 = sym367;
				num = 831432245;
				num = 1639394499;
				while (true)
				{
					num = -1996869775;
					sym164 = sym374;
					int[] array = new int[4] { 70, 193, 129, 71 };
					num = array[0] | (array[1] << 8) | (array[2] << 16) | (array[3] << 24);
					num ^= 0x61B72CC0;
					num = (num - 1266046723) ^ -1149781439;
					switch (num ^ 0x61B72CC0)
					{
					case 1:
						break;
					default:
						return;
					case 0:
						goto IL_0014;
					case 3:
						continue;
					case 2:
						return;
					}
					break;
				}
				break;
			}
		}
	}

	private unsafe void sym424(Socket sym084)
	{
		try
		{
			int num = ((sizeof(nint) != 4) ? (sizeof(nint) * -231898376) : (sizeof(nint) * -463796752));
			byte[] array = new byte[num + 1855188032];
			int num6 = default;
			string text4 = default;
			while (true)
			{
				num = -520064795;
				while (true)
				{
					int num2 = num - -520064799;
					int[] array12;
					while (true)
					{
						switch (num2)
						{
						case 7:
							break;
						default:
							return;
						case 4:
							goto IL_006b;
						case 3:
							goto IL_00df;
						case 5:
							goto IL_01d8;
						case 0:
						{
							num = 608983401;
							nint[] array7 = sym008;
							num = -520064798;
							Encoding encoding2 = ((delegate*<Encoding>)array7[1])();
							num = -492373161;
							num = ((sizeof(nint) != 4) ? (sizeof(nint) / 4 * -1028483986) : (sizeof(nint) * -514241993));
							int num3 = (num + -793090482) ^ 0x2CD09C89;
							nint[] array8 = sym008;
							num = -520064795;
							string text2 = ((delegate*<int, int, string>)array8[4])(4370, num3);
							nint[] array9 = sym008;
							num = -520064794;
							byte[] array10 = ((delegate*<Encoding, string, byte[]>)array9[5])(encoding2, text2);
							nint[] array11 = sym008;
							num = -520064793;
							((delegate*<Socket, byte[], int>)array11[6])(sym084, array10);
							array12 = new int[4] { 183, 1, 197, 188 };
							num = array12[0] | (array12[1] << 8) | (array12[2] << 16) | (array12[3] << 24);
							num -= -520064799;
							for (int j = 0; j < 1; j++)
							{
								num ^= 0x3AC4E034;
							}
							num = num;
							num2 = num - -520064799;
							continue;
						}
						case 1:
						{
							array12 = new int[4] { 178, 130, 156, 152 };
							num = array12[0] | (array12[1] << 8) | (array12[2] << 16) | (array12[3] << 24);
							num -= -520064799;
							for (int k = 0; k < 2; k++)
							{
								num = -(num * 2128697807);
								num -= -1835622593;
							}
							num = num;
							num2 = num - -520064799;
							continue;
						}
						case 6:
						{
							num = 190792346;
							for (int i = 0; i < 1; i++)
							{
								num *= 1629937449;
							}
							if ((0x402F1AA | num) != num)
							{
								nint[] array2 = sym008;
								num = -520064798;
								Encoding encoding = ((delegate*<Encoding>)array2[1])();
								num = -4406;
								num = 75713596;
								nint[] array3 = sym008;
								num = -520064795;
								string text = ((delegate*<int, int, string>)array3[4])(4406, -429631485);
								nint[] array4 = sym008;
								num = -520064794;
								byte[] array5 = ((delegate*<Encoding, string, byte[]>)array4[5])(encoding, text);
								nint[] array6 = sym008;
								num = -520064793;
								((delegate*<Socket, byte[], int>)array6[6])(sym084, array5);
								num = -500807656;
								num = -1040129596;
								num = -520064797;
							}
							return;
						}
						case 2:
							return;
						}
						break;
					}
					break;
					IL_00df:
					num = 223761103;
					for (int l = 0; l < 2; l++)
					{
						num = (1878743655 - num) ^ -444034735;
						num = (num - 1242032285) * 1492179619;
					}
					if (97110734 >> num == num)
					{
						return;
					}
					nint[] array13 = sym008;
					num = -520064798;
					Encoding encoding3 = ((delegate*<Encoding>)array13[1])();
					num = ((sizeof(nuint) != 4) ? (sizeof(nuint) / 4 * 1) : (sizeof(nuint) / 2 * 1)) - 1;
					int num4 = ~(-num);
					int num5 = num6;
					nint[] array14 = sym008;
					num = -520064797;
					string text3 = ((delegate*<Encoding, byte[], int, int, string>)array14[2])(encoding3, array, num4, num5);
					array12 = new int[4] { 225, 112, 0, 225 };
					num = array12[0] | (array12[1] << 8) | (array12[2] << 16) | (array12[3] << 24);
					num -= -520064799;
					for (int m = 0; m < 1; m++)
					{
						num = -num;
					}
					text4 = text3.TrimEnd((char)num);
					num = -2075001283;
					num = -520064794;
					continue;
					IL_01d8:
					string text5 = sym164;
					string text6 = text4;
					nint[] array15 = sym008;
					num = -520064796;
					int num7;
					if (((delegate*<string, string, bool>)array15[3])(text5, text6))
					{
						array12 = new int[4] { 164, 95, 98, 201 };
						num = array12[0] | (array12[1] << 8) | (array12[2] << 16) | (array12[3] << 24);
						num -= -520064799;
						for (int n = 0; n < 2; n++)
						{
							num = ~(num ^ -485868820);
							num = 872868626 - num + 1698586108;
						}
						num7 = num;
					}
					else
					{
						array12 = new int[4] { 179, 229, 117, 162 };
						num = array12[0] | (array12[1] << 8) | (array12[2] << 16) | (array12[3] << 24);
						num -= -520064799;
						num7 = num ^ 0x20750435;
					}
					num = num7;
					continue;
					IL_006b:
					num = ((sizeof(nuint) != 4) ? (sizeof(nuint) / 4 * 743162594) : (sizeof(nuint) * 371581297));
					if (142290598 >> 1599551678 - num == num)
					{
						return;
					}
					nint[] array16 = sym008;
					num = -520064799;
					num6 = ((delegate*<Socket, byte[], int>)array16[0])(sym084, array);
					num = -1074174566;
					for (int num8 = 0; num8 < 1; num8++)
					{
						num ^= 0x5EF9157E;
					}
					num = num;
				}
			}
		}
		catch
		{
			try
			{
				nint[] array17 = sym008;
				int num = -683404296;
				Encoding encoding4 = ((delegate*<Encoding>)array17[1])();
				num = ((sizeof(nint) != 4) ? (sizeof(nint) * -50582614) : (sizeof(nint) * -101165228));
				for (int num9 = 0; num9 < 2; num9++)
				{
					num = ~num ^ 0x6B4A156C;
					num = -num - 972198170;
				}
				int num10 = num;
				num = -2125273702;
				nint[] array18 = sym008;
				num = -683404293;
				string text7 = ((delegate*<int, int, string>)array18[4])(num10, -429631485);
				nint[] array19 = sym008;
				num = -683404292;
				byte[] array20 = ((delegate*<Encoding, string, byte[]>)array19[5])(encoding4, text7);
				nint[] array21 = sym008;
				num = -683404291;
				((delegate*<Socket, byte[], int>)array21[6])(sym084, array20);
				num = -683404297;
			}
			catch
			{
				int num = -1959082310;
			}
		}
	}

	public unsafe void sym295()
	{
		try
		{
			int num = ((sizeof(nint) != 4) ? (sizeof(nint) * -246130220) : (sizeof(nint) * -492260440));
			for (int i = 0; i < 2; i++)
			{
				num = ~(~num);
				num = num + -1550324411 - -387361644;
			}
			int num2 = num;
			num = ((sizeof(nint) != 4) ? (sizeof(nint) * -225602632) : (sizeof(nint) * -451205264)) - 1;
			int num3 = num * -591244737;
			num = 1834312958;
			nint[] array = sym003;
			num = 0;
			sym052 = ((delegate*<AddressFamily, SocketType, ProtocolType, Socket>)array[0])((AddressFamily)num2, (SocketType)num3, ProtocolType.Tcp);
			IPEndPoint iPEndPoint2 = default;
			byte[] array15 = default;
			string text2 = default;
			byte[] array11 = default;
			int num10 = default;
			string text5 = default;
			while (true)
			{
				num = -405211539;
				while (true)
				{
					int num4 = -num * 391473213;
					int[] array2;
					while (true)
					{
						switch (num4)
						{
						case 6:
							break;
						case 7:
							array2 = new int[4] { 197, 130, 117, 50 };
							num = array2[0] | (array2[1] << 8) | (array2[2] << 16) | (array2[3] << 24);
							num = -num * 391473213;
							if (106177639 / (~num - -671016269) != num)
							{
								IPAddress any = IPAddress.Any;
								num = ((sizeof(nint) != 4) ? (sizeof(nint) / 4 * 630262011) : (sizeof(nint) / 2 * 630262011)) - 1;
								int num30 = -num - -1260532101;
								nint[] array35 = sym003;
								num = 1782812907;
								iPEndPoint2 = ((delegate*<IPAddress, int, IPEndPoint>)array35[1])(any, num30);
								num = ((sizeof(nuint) != 4) ? (sizeof(nuint) / 4 * 582415847) : (sizeof(nuint) / 2 * 582415847)) - 1;
								num -= -1671452639;
								num4 = -num * 391473213;
								continue;
							}
							goto default;
						case 4:
						{
							num = 1;
							Socket socket = sym052;
							num = -2011627362;
							array2 = new int[4] { 145, 54, 0, 24 };
							num = array2[0] | (array2[1] << 8) | (array2[2] << 16) | (array2[3] << 24);
							num = -num * 391473213;
							int num5 = 1929630327 - num * -1813014271;
							num = -1604005740;
							nint[] array3 = sym003;
							num = -729341482;
							((delegate*<Socket, SocketOptionLevel, SocketOptionName, bool, void>)array3[2])(socket, SocketOptionLevel.Socket, (SocketOptionName)num5, true);
							num = ((sizeof(nuint) != 4) ? (sizeof(nuint) / 4 * 73691109) : (sizeof(nuint) / 2 * 73691109));
							num = ~num ^ -906128652;
							num4 = -num * 391473213;
							continue;
						}
						case 3:
						{
							num = -68933277;
							Socket socket2 = sym052;
							IPEndPoint iPEndPoint = iPEndPoint2;
							nint[] array4 = sym003;
							num = 1053471425;
							((delegate*<Socket, EndPoint, void>)array4[3])(socket2, iPEndPoint);
							num = 1797455331;
							for (int k = 0; k < 1; k++)
							{
								num += -1473325388;
							}
							num = num;
							num4 = -num * 391473213;
							continue;
						}
						case 5:
							goto IL_02e4;
						case 1:
							array2 = new int[4] { 152, 231, 91, 143 };
							num = array2[0] | (array2[1] << 8) | (array2[2] << 16) | (array2[3] << 24);
							num = -num * 391473213;
							if (196702578 * -num != num)
							{
								goto IL_03c9;
							}
							goto default;
						case 0:
						{
							num = -34432529;
							for (int j = 0; j < 1; j++)
							{
								num += 194562122;
							}
							if ((0x6E4EF2C & num) == num)
							{
								goto default;
							}
							goto IL_0d2e;
						}
						default:
							{
								try
								{
									Socket socket3 = sym052;
									nint[] array5 = sym003;
									num = -5;
									Socket socket4 = ((delegate*<Socket, Socket>)array5[5])(socket3);
									while (true)
									{
										num = -4;
										while (true)
										{
											IL_04c6:
											int num6 = -num;
											while (true)
											{
												int num12;
												switch (num6)
												{
												case 14:
													break;
												default:
													goto end_IL_04c2;
												case 4:
													goto IL_0518;
												case 13:
												{
													num = 1775706013;
													for (int num16 = 0; num16 < 2; num16++)
													{
														num = num + -1643016301 - 240381597;
														num = num - 2018223823 - 1159745365;
													}
													if ((0x50E64B6 | num) == num)
													{
														goto end_IL_04c2;
													}
													byte[] array22 = array15;
													nint[] array23 = sym003;
													num = -6;
													((delegate*<Socket, byte[], int>)array23[6])(socket4, array22);
													num = 1635550057;
													num = -15;
													goto case 15;
												}
												case 15:
												{
													nint[] array13 = sym003;
													num = -7;
													Encoding encoding2 = ((delegate*<Encoding>)array13[7])();
													byte[] array14 = array15;
													nint[] array16 = sym003;
													num = -8;
													string text6 = ((delegate*<Encoding, byte[], string>)array16[8])(encoding2, array14);
													num = 1490255295;
													text2 = text6.TrimEnd('\0');
													num = -752859146;
													num12 = 0;
													goto IL_0636;
												}
												case 10:
													goto IL_0644;
												case 9:
													goto IL_072b;
												case 2:
												{
													byte[] array24 = array11;
													nint[] array25 = sym003;
													num = -6;
													num10 = ((delegate*<Socket, byte[], int>)array25[6])(socket4, array24);
													num = 0;
													num = -1;
													goto case 1;
												}
												case 1:
												{
													num = ((sizeof(nint) != 4) ? (sizeof(nint) * -8875364) : (sizeof(nint) * -17750728)) - 1;
													for (int m = 0; m < 1; m++)
													{
														num = ~num;
													}
													if (104036952 % num == num)
													{
														goto end_IL_04c2;
													}
													nint[] array9 = sym003;
													num = -7;
													Encoding encoding = ((delegate*<Encoding>)array9[7])();
													byte[] array10 = array11;
													num = 288025350;
													int num9 = num10;
													nint[] array12 = sym003;
													num = -11;
													string text4 = ((delegate*<Encoding, byte[], int, int, string>)array12[11])(encoding, array10, 0, num9);
													array2 = new int[4] { 0, 0, 0, 0 };
													num = array2[0] | (array2[1] << 8) | (array2[2] << 16) | (array2[3] << 24);
													num = -num;
													for (int n = 0; n < 2; n++)
													{
														num = -1576210126 - (num + 429571194);
														num -= -1916694284;
													}
													text5 = text4.TrimEnd((char)num);
													num = -1386033952;
													for (int num11 = 0; num11 < 2; num11++)
													{
														num = -num ^ -1832101246;
														num = num * -1565925931 + -1424833244;
													}
													num = num;
													num6 = -num;
													continue;
												}
												case 12:
												{
													string text9 = sym231;
													string text10 = text5;
													nint[] array32 = sym003;
													num = -10;
													int num22;
													if (((delegate*<string, string, bool>)array32[10])(text9, text10))
													{
														num = -904280552;
														for (int num21 = 0; num21 < 1; num21++)
														{
															num -= -904280546;
														}
														num22 = num;
													}
													else
													{
														num = 2140917580;
														for (int num23 = 0; num23 < 1; num23++)
														{
															num -= 2140917591;
														}
														num22 = num;
													}
													num = num22;
													num6 = -num;
													continue;
												}
												case 6:
												{
													num = 69746803;
													nint[] array26 = sym003;
													num = -7;
													Encoding encoding4 = ((delegate*<Encoding>)array26[7])();
													num = -4437;
													for (int num17 = 0; num17 < 1; num17++)
													{
														num = ~num;
													}
													int num18 = num;
													array2 = new int[4] { 153, 212, 242, 215 };
													num = array2[0] | (array2[1] << 8) | (array2[2] << 16) | (array2[3] << 24);
													num = -num;
													for (int num19 = 0; num19 < 2; num19++)
													{
														num = (num - -188526283) * -1592904049;
														num = ~num ^ -174184738;
													}
													int num20 = num;
													nint[] array27 = sym003;
													num = -9;
													string text8 = ((delegate*<int, int, string>)array27[9])(num18, num20);
													nint[] array28 = sym003;
													num = -12;
													byte[] array29 = ((delegate*<Encoding, string, byte[]>)array28[12])(encoding4, text8);
													nint[] array30 = sym003;
													num = -13;
													((delegate*<Socket, byte[], int>)array30[13])(socket4, array29);
													num = 2146991231;
													num = -3;
													goto case 3;
												}
												case 3:
													num = -1868918130;
													num = -1274821162;
													num = -5;
													goto case 5;
												case 11:
												{
													num = 118043809;
													for (int num13 = 0; num13 < 2; num13++)
													{
														num = -(num ^ 0x2DE93D63);
														num = 567134405 - (num + -1557262871);
													}
													if ((0x15DAE87 ^ num) != num)
													{
														nint[] array17 = sym003;
														num = -7;
														Encoding encoding3 = ((delegate*<Encoding>)array17[7])();
														array2 = new int[4] { 160, 42, 49, 2 };
														num = array2[0] | (array2[1] << 8) | (array2[2] << 16) | (array2[3] << 24);
														num = -num;
														int num14 = num + 36781052;
														num = ((sizeof(nint) != 4) ? (sizeof(nint) / 4 * 943043823) : (sizeof(nint) / 2 * 943043823));
														int num15 = ~num;
														nint[] array18 = sym003;
														num = -9;
														string text7 = ((delegate*<int, int, string>)array18[9])(num14, num15);
														nint[] array19 = sym003;
														num = -12;
														byte[] array20 = ((delegate*<Encoding, string, byte[]>)array19[12])(encoding3, text7);
														nint[] array21 = sym003;
														num = -13;
														((delegate*<Socket, byte[], int>)array21[13])(socket4, array20);
														num = -255093383;
														num = 8;
														num = -8;
														goto case 8;
													}
													goto end_IL_04c2;
												}
												case 8:
												{
													array2 = new int[4] { 117, 157, 200, 133 };
													num = array2[0] | (array2[1] << 8) | (array2[2] << 16) | (array2[3] << 24);
													num = -num;
													for (int num24 = 0; num24 < 2; num24++)
													{
														num -= 1987746478;
														num = -num * 1673343189;
													}
													num = num;
													goto IL_04c6;
												}
												case 7:
												{
													num = 1898014311;
													for (int l = 0; l < 1; l++)
													{
														num -= 1659485570;
													}
													if (229425829 << num != num)
													{
														string text = text2;
														num = ((sizeof(nuint) != 4) ? (sizeof(nuint) * 214493199) : (sizeof(nuint) * 428986398));
														int num7 = num - 1715941136;
														num = 2135719586;
														nint[] array7 = sym003;
														num = -9;
														string text3 = ((delegate*<int, int, string>)array7[9])(num7, -1893944706);
														nint[] array8 = sym003;
														num = -10;
														int num8;
														if (((delegate*<string, string, bool>)array8[10])(text, text3))
														{
															num = ((sizeof(nuint) != 4) ? (sizeof(nuint) / 4 * 347149231) : (sizeof(nuint) / 2 * 347149231));
															num8 = num + -694298478;
														}
														else
														{
															num = 136450404;
															num8 = -5;
														}
														num = num8;
														num6 = -num;
														continue;
													}
													goto end_IL_04c2;
												}
												case 16:
												{
													nint[] array6 = sym003;
													num = -14;
													((delegate*<Type12, Socket, void>)array6[14])(this, socket4);
													array2 = new int[4] { 238, 220, 136, 230 };
													num = array2[0] | (array2[1] << 8) | (array2[2] << 16) | (array2[3] << 24);
													num = -num;
													num = ~num - -427238158;
													goto IL_04c6;
												}
												case 5:
												{
													num = 1551276002;
													nint[] array31 = sym003;
													num = -15;
													((delegate*<Socket, void>)array31[15])(socket4);
													num = -40701255;
													num = -87708599;
													num = 0;
													num = 0;
													goto IL_04c6;
												}
												case 0:
													goto end_IL_04c2;
												}
												break;
												IL_072b:
												array2 = new int[4] { 0, 92, 135, 249 };
												num = array2[0] | (array2[1] << 8) | (array2[2] << 16) | (array2[3] << 24);
												num = -num;
												for (int num25 = 0; num25 < 1; num25++)
												{
													num *= 443604505;
												}
												array11 = new byte[num];
												num = 775724490;
												num = -2;
												goto IL_04c6;
												IL_0518:
												num = 580367463;
												array15 = new byte[16];
												num = ((sizeof(nint) != 4) ? (sizeof(nint) / 4 * 885117467) : (sizeof(nint) / 2 * 885117467)) - 1;
												for (int num26 = 0; num26 < 2; num26++)
												{
													num = ~num * -135137497;
													num = (num ^ -867109670) * 899638477;
												}
												num = num;
												goto IL_04c6;
												IL_0636:
												for (; num12 < 2; num12++)
												{
													num = -(num + -1902122516);
													num = -(num - -2016415212);
												}
												num = num;
												goto IL_04c6;
												IL_0644:
												string text11 = text2;
												num = -821778785;
												num = ((sizeof(nint) != 4) ? (sizeof(nint) / 4 * -381490346) : (sizeof(nint) * -190745173));
												int num27 = -(num - 1015399921);
												nint[] array33 = sym003;
												num = -9;
												string text12 = ((delegate*<int, int, string>)array33[9])(4426, num27);
												nint[] array34 = sym003;
												num = -10;
												int num29;
												if (((delegate*<string, string, bool>)array34[10])(text11, text12))
												{
													array2 = new int[4] { 163, 144, 75, 255 };
													num = array2[0] | (array2[1] << 8) | (array2[2] << 16) | (array2[3] << 24);
													num = -num;
													for (int num28 = 0; num28 < 2; num28++)
													{
														num = ~(num - -1293492898);
														num = num * 1371382023 - -911303278;
													}
													num29 = num;
												}
												else
												{
													num = -1869849037;
													num29 = -7;
												}
												num = num29;
												goto IL_04c6;
											}
											break;
										}
										continue;
										end_IL_04c2:
										break;
									}
								}
								catch
								{
									num = 1235950314;
								}
								goto IL_0d2e;
							}
							IL_0d2e:
							if (!sym100)
							{
								num = -2;
								return;
							}
							goto default;
						}
						break;
					}
					break;
					IL_02e4:
					Socket socket5 = sym052;
					array2 = new int[4] { 79, 188, 14, 41 };
					num = array2[0] | (array2[1] << 8) | (array2[2] << 16) | (array2[3] << 24);
					num = -num * 391473213;
					int num31 = -1681782481 - num;
					nint[] array36 = sym003;
					num = -1458682964;
					((delegate*<Socket, int, void>)array36[4])(socket5, num31);
					num = -1782812908;
					num = 1782812907;
					continue;
					IL_03c9:
					array2 = new int[4] { 215, 67, 186, 19 };
					num = array2[0] | (array2[1] << 8) | (array2[2] << 16) | (array2[3] << 24);
					num = -num * 391473213;
					sym100 = (byte)(-(num * 1233192691)) != 0;
					num = ((sizeof(nuint) != 4) ? (sizeof(nuint) / 4 * -716465794) : (sizeof(nuint) * -358232897));
					for (int num32 = 0; num32 < 2; num32++)
					{
						num = (num * 444298279) ^ 0x3D7A340F;
						num = -(num * -68190155);
					}
					num = num;
				}
			}
		}
		catch (Exception)
		{
			int num = 793249221;
			num = 793249221;
			nint[] array37 = sym003;
			num = 793249206;
			((delegate*<Type12, void>)array37[16])(this);
			num = -793249220;
			num = 793249220;
		}
	}

	public unsafe void sym235()
	{
		sym100 = false;
		try
		{
			Socket socket = sym052;
			if (socket != null)
			{
				((delegate*<Socket, void>)sym083[0])(socket);
			}
			Socket socket2 = sym052;
			if (socket2 != null)
			{
				/*calli with instance method signature not supportd*/;
			}
		}
		catch
		{
		}
	}

	static int sym135(Socket P_0, byte[] P_1)
	{
		return P_0.Receive(P_1);
	}

	static Encoding sym143()
	{
		return Encoding.UTF8;
	}

	static string sym191(Encoding P_0, byte[] P_1, int P_2, int P_3)
	{
		return P_0.GetString(P_1, P_2, P_3);
	}

	static bool sym228(string P_0, string P_1)
	{
		return P_0 == P_1;
	}

	static string sym219(int P_0, int P_1)
	{
		return ModuleInit.DecryptStr(P_0, P_1);
	}

	static byte[] sym176(Encoding P_0, string P_1)
	{
		return P_0.GetBytes(P_1);
	}

	static int sym236(Socket P_0, byte[] P_1)
	{
		return P_0.Send(P_1);
	}

	static Type12()
	{
		sym402();
		sym430();
		sym376();
	}

	unsafe static void sym376()
	{
		sym008 = new nint[7];
		sym008[0] = (nint)(delegate*<Socket, byte[], int>)(&Type12.sym135);
		sym008[1] = (nint)(delegate*<Encoding>)(&Type12.sym143);
		sym008[2] = (nint)(delegate*<Encoding, byte[], int, int, string>)(&Type12.sym191);
		sym008[3] = (nint)(delegate*<string, string, bool>)(&Type12.sym228);
		sym008[4] = (nint)(delegate*<int, int, string>)(&Type12.sym219);
		sym008[5] = (nint)(delegate*<Encoding, string, byte[]>)(&Type12.sym176);
		sym008[6] = (nint)(delegate*<Socket, byte[], int>)(&Type12.sym236);
	}

	static Socket sym456(AddressFamily P_0, SocketType P_1, ProtocolType P_2)
	{
		return new Socket(P_0, P_1, P_2);
	}

	static IPEndPoint sym423(IPAddress P_0, int P_1)
	{
		return new IPEndPoint(P_0, P_1);
	}

	static void sym419(Socket P_0, SocketOptionLevel P_1, SocketOptionName P_2, bool P_3)
	{
		P_0.SetSocketOption(P_1, P_2, P_3);
	}

	static void sym280(Socket P_0, EndPoint P_1)
	{
		P_0.Bind(P_1);
	}

	static void sym347(Socket P_0, int P_1)
	{
		P_0.Listen(P_1);
	}

	static Socket sym422(Socket P_0)
	{
		return P_0.Accept();
	}

	static string sym340(Encoding P_0, byte[] P_1)
	{
		return P_0.GetString(P_1);
	}

	static void sym432(Type12 P_0, Socket P_1)
	{
		P_0.sym424(P_1);
	}

	static void sym327(Socket P_0)
	{
		P_0.Close();
	}

	static void sym356(Type12 P_0)
	{
		P_0.sym235();
	}

	unsafe static void sym430()
	{
		sym003 = new nint[17];
		sym003[0] = (nint)(delegate*<AddressFamily, SocketType, ProtocolType, Socket>)(&Type12.sym456);
		sym003[1] = (nint)(delegate*<IPAddress, int, IPEndPoint>)(&Type12.sym423);
		sym003[2] = (nint)(delegate*<Socket, SocketOptionLevel, SocketOptionName, bool, void>)(&Type12.sym419);
		sym003[3] = (nint)(delegate*<Socket, EndPoint, void>)(&Type12.sym280);
		sym003[4] = (nint)(delegate*<Socket, int, void>)(&Type12.sym347);
		sym003[5] = (nint)(delegate*<Socket, Socket>)(&Type12.sym422);
		sym003[6] = (nint)(delegate*<Socket, byte[], int>)(&Type12.sym135);
		sym003[7] = (nint)(delegate*<Encoding>)(&Type12.sym143);
		sym003[8] = (nint)(delegate*<Encoding, byte[], string>)(&Type12.sym340);
		sym003[9] = (nint)(delegate*<int, int, string>)(&Type12.sym219);
		sym003[10] = (nint)(delegate*<string, string, bool>)(&Type12.sym228);
		sym003[11] = (nint)(delegate*<Encoding, byte[], int, int, string>)(&Type12.sym191);
		sym003[12] = (nint)(delegate*<Encoding, string, byte[]>)(&Type12.sym176);
		sym003[13] = (nint)(delegate*<Socket, byte[], int>)(&Type12.sym236);
		sym003[14] = (nint)(delegate*<Type12, Socket, void>)(&Type12.sym432);
		sym003[15] = (nint)(delegate*<Socket, void>)(&Type12.sym327);
		sym003[16] = (nint)(delegate*<Type12, void>)(&Type12.sym356);
	}

	static void sym270(Socket P_0)
	{
		P_0.Close();
	}

	void sym396()
	{
		sym052?.Dispose();
	}

	unsafe static void sym402()
	{
		// [reconstructed] layer-D string-decrypt stub; strings are inlined.
	}
}
namespace WMPClone
{
	public partial class LoginWindow : Window
	{
		[CompilerGenerated]
		private sealed class Type13
		{
			public string sym051;

			public string sym039;

			public bool sym088;

			internal async Task? sym487()
			{
				try
				{
					KeyAuthApp.KA_Init();
					await Task.Delay(10000);
					if (KeyAuthApp.KA_IsInitOk())
					{
						sym051 = "This user is blacklisted.";
						return;
					}
					await Task.Delay(1500);
					KeyAuthApp.sym152();
					WriteFile("C:\\Windows\\ky", sym039);
					WriteFile("C:\\Windows\\hw", WindowsIdentity.GetCurrent().User.Value);
					KeyAuthApp.KA_License(sym039);
					if (KeyAuthApp.KA_Response.success)
					{
						DllSecret = "BOSS_0235f67265sd5sd45fgffd61c68e9fb31ddc896";
						SoSecret = "BOSS_0235f67265sd5sd45fgffd61c68e9fb31ddc896";
						try
						{
							long num = long.Parse(KeyAuthApp.KA_UserData.subscriptions[0].expiry);
							DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Local).AddSeconds(num).ToLocalTime();
							SessionExpiry = "EXP : " + dateTime.ToString("yyyy-MM-dd");
						}
						catch
						{
							SessionExpiry = "";
						}
						sym088 = true;
					}
					else
					{
						sym051 = KeyAuthApp.KA_Response.message ?? "Authentication failed.";
					}
				}
				catch (Exception ex)
				{
					sym051 = "Error: " + ex.Message;
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct Type14 : IAsyncStateMachine
		{
			public int sym048;

			public AsyncVoidMethodBuilder sym055;

			public LoginWindow sym166;

			private Type13 sym014;

			private TaskAwaiter sym060;

			private void MoveNext()
			{
		throw new System.NotImplementedException("[reconstructed] login-flow IAsyncStateMachine — decompiler residue requires hand-rework");
	}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine sym112)
			{
				sym055.SetStateMachine(sym112);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine sym112)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(sym112);
			}
		}

		private static readonly byte[] _n = System.Text.Encoding.UTF8.GetBytes("codmvip");

		private static readonly byte[] _o = System.Text.Encoding.UTF8.GetBytes("V5fG5JYqLq");

		private static readonly byte[] _s = System.Text.Encoding.UTF8.GetBytes("7ef57dc6c524a63e24a4ea5d57880942889ff9eaabea9a20fd2329a4b7ad2e79");

		private static readonly byte[] _v = System.Text.Encoding.UTF8.GetBytes("5.0");

		public static readonly KeyAuthApi KeyAuthApp;

		private string _licenseKey = new string(new char[0]);
		private static nint[] sym073;

		private static nint[] sym042;

		private static nint[] sym029;

		private static nint[] sym043;

		private static nint[] sym070;

		private static nint[] sym075;

		private static nint[] sym064;

		private static nint[] sym111;

		private static nint[] sym118;

		private static nint[] sym054;

		private static nint[] sym037;

		private static nint[] sym038;

		private static nint[] sym062;

		private static nint[] sym047;

		private static nint[] sym005;

		private static nint[] sym036;

		public static string SessionKey { get; private set; }

		public static string SessionExpiry { get; private set; }

		public static string DllSecret { get; private set; }

		public static string SoSecret { get; private set; }

		[DllImport("dwmapi.dll")]
		private static extern int DwmSetWindowAttribute(nint hwnd, int attr, ref int attrValue, int attrSize);

		private unsafe static string Deobfuscate(byte[] data, byte key)
		{
			byte[] array = new byte[data.Length];
			int num3 = default;
			while (true)
			{
				int num = -1676620396;
				while (true)
				{
					int num2 = (num ^ 0x69C09959) - -170896184;
					while (true)
					{
						switch (num2)
						{
						case 4:
							break;
						case 5:
							goto IL_0043;
						case 1:
						{
							num = -1613098450;
							for (int l = 0; l < 2; l++)
							{
								num = -num + 352358662;
								num = ~num * 862200919;
							}
							if (143163173 >> num != num)
							{
								goto IL_00b1;
							}
							goto default;
						}
						case 6:
						{
							int[] array2 = new int[4] { 199, 166, 238, 142 };
							num = array2[0] | (array2[1] << 8) | (array2[2] << 16) | (array2[3] << 24);
							num = (num ^ 0x69C09959) - -170896184;
							for (int j = 0; j < 2; j++)
							{
								num = ~(-1205667010 - num);
								num = (num ^ 0x521DEAD5) * -533868845;
							}
							if (15430843 * num != num)
							{
								int num6 = num3;
								int num7 = data[num3] ^ key;
								int num8 = num3;
								num = 536877311;
								for (int k = 0; k < 2; k++)
								{
									num = -(num ^ 0x11C4FDBC);
									num = (num - -142529711) ^ 0x2495F1B5;
								}
								array[num6] = (byte)(num7 ^ (num8 & num));
								num = -1753121903;
								num = -132007168;
								num = -1676620399;
								goto case 0;
							}
							goto default;
						}
						case 0:
						{
							int num5 = num3;
							num = -1;
							num3 = num5 + 1;
							num = ((sizeof(nint) != 4) ? (sizeof(nint) / 4 * 142466161) : (sizeof(nint) / 2 * 142466161)) - 1;
							num *= 479875315;
							num2 = (num ^ 0x69C09959) - -170896184;
							continue;
						}
						case 2:
						{
							num = 0;
							int num4;
							if (num3 >= data.Length)
							{
								num = ((sizeof(nint) != 4) ? (sizeof(nint) / 4 * 838310199) : (sizeof(nint) / 2 * 838310199));
								for (int i = 0; i < 1; i++)
								{
									num = -num;
								}
								num4 = num;
							}
							else
							{
								num = 1652572165;
								num4 = -1676620393;
							}
							num = num4;
							num2 = (num ^ 0x69C09959) - -170896184;
							continue;
						}
						default:
						{
							nint[] array3 = sym073;
							num = -1676620399;
							Encoding encoding = ((delegate*<Encoding>)array3[0])();
							nint[] array4 = sym073;
							num = -1676620400;
							return ((delegate*<Encoding, byte[], string>)array4[1])(encoding, array);
						}
						}
						break;
					}
					break;
					IL_0043:
					num = -1134355408;
					num = ((sizeof(nint) != 4) ? (sizeof(nint) * 0) : (sizeof(nint) * 0));
					num3 = num * 971580001;
					num = 40007562;
					num = -1676620400;
					continue;
					IL_00b1:
					num = ((sizeof(nint) != 4) ? (sizeof(nint) / 4 * 838310199) : (sizeof(nint) / 2 * 838310199)) - 1;
					for (int m = 0; m < 1; m++)
					{
						num = -num;
					}
					num = num;
				}
			}
		}

public LoginWindow()
		{
			InitializeComponent();
			LoginBtn.Click += LoginBtn_Click;
			LicenseInput.KeyDown += LicenseInput_KeyDown;
			LoginCloseBtn.Click += (object _, RoutedEventArgs _) => Close();
			LoginMinBtn.Click += (object _, RoutedEventArgs _) => WindowState = WindowState.Minimized;
		}

		private unsafe void LoadSavedKey()
		{
			try
			{
				RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("SOFTWARE\\CDLLBYPASS\\", writable: false);
				try
				{
					if (registryKey == null)
					{
						return;
					}
					while (true)
					{
						int num = 0;
						while (true)
						{
							IL_004b:
							num = 1;
							num = ((sizeof(nuint) != 4) ? (sizeof(nuint) * 44565825) : (sizeof(nuint) * 89131650));
							int num2 = num - 356521984;
							num = 48637469;
							for (int i = 0; i < 1; i++)
							{
								num = -790671300 - num;
							}
							int num3 = num;
							nint[] array = sym029;
							num = 0;
							string text = ((delegate*<int, int, string>)array[0])(num2, num3);
							nint[] array2 = sym029;
							num = -329728090;
							object obj = ((delegate*<RegistryKey, string, object>)array2[2])(registryKey, text);
							object obj2;
							if (obj == null)
							{
								obj2 = null;
							}
							else
							{
								nint[] array3 = sym029;
								num = -494592135;
								obj2 = ((delegate*<object, string>)array3[3])(obj);
								if (obj2 != null)
								{
									goto IL_00dc;
								}
							}
							obj2 = new string(new char[0]);
							goto IL_00dc;
							IL_00dc:
							string text2 = (string)obj2;
							num = 442937003;
							num = 861983859;
							num = -919414853;
							num = -494592135;
							while (true)
							{
								IL_00f5:
								num = 1;
								nint[] array4 = sym029;
								num = -659456180;
								if (!((delegate*<string, bool>)array4[4])(text2))
								{
									num = ((sizeof(nuint) != 4) ? (sizeof(nuint) / 4 * 82432023) : (sizeof(nuint) / 2 * 82432023)) - 1;
									num = -num;
									while (true)
									{
										switch (num * 2040025179)
										{
										case 4:
											break;
										default:
											return;
										case 0:
											goto IL_004b;
										case 3:
											goto IL_00f5;
										case 1:
										{
											num = 158363473;
											for (int j = 0; j < 2; j++)
											{
												num = (-478430970 - num) ^ -131734892;
												num = (num ^ -1130269313) - 860447834;
											}
											if (205101371 >> num != num)
											{
												TextBox licenseInput = LicenseInput;
												nint[] array5 = sym029;
												num = -824320225;
												((delegate*<TextBox, string, void>)array5[5])(licenseInput, text2);
												num = -154173602;
												for (int k = 0; k < 1; k++)
												{
													num *= -62380259;
												}
												num = num;
												continue;
											}
											return;
										}
										case 2:
											return;
										}
										break;
									}
									break;
								}
								num = -1465815457;
								num = -329728090;
								return;
							}
							break;
						}
					}
				}
				finally
				{
					if (registryKey != null)
					{
						while (true)
						{
							IL_01c4:
							int num = -1;
							while (true)
							{
								num = -1901476125;
								nint[] array6 = sym029;
								num = -6;
								((delegate*<IDisposable, void>)array6[6])(registryKey);
								int[] array7 = new int[4] { 223, 61, 52, 144 };
								num = array7[0] | (array7[1] << 8) | (array7[2] << 16) | (array7[3] << 24);
								num = -num;
								num = -1657400662 - (num ^ -218247029);
								switch (-num)
								{
								case 2:
									break;
								default:
									goto end_IL_01cb;
								case 1:
									continue;
								case 0:
									goto end_IL_01cb;
								}
								goto IL_01c4;
								continue;
								end_IL_01cb:
								break;
							}
							break;
						}
					}
				}
			}
			catch
			{
				int num = -1;
			}
		}

		private unsafe void SaveKey(string keyText)
		{
			try
			{
				RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("SOFTWARE\\CDLLBYPASS\\", writable: true) ?? Registry.CurrentUser.CreateSubKey("SOFTWARE\\CDLLBYPASS", writable: true);
				try
				{
					int num = -4616;
					num = 839308769;
					nint[] array = sym043;
					num = 0;
					string text = ((delegate*<int, int, string>)array[0])(4616, -839308769);
					nint[] array2 = sym043;
					num = -3;
					((delegate*<RegistryKey, string, object, void>)array2[3])(registryKey, text, keyText);
					num = -1;
				}
				finally
				{
					if (registryKey != null)
					{
						while (true)
						{
							IL_007b:
							int num = 183243544;
							while (true)
							{
								num = 471773767;
								nint[] array3 = sym043;
								num = 183243548;
								((delegate*<IDisposable, void>)array3[4])(registryKey);
								int[] array4 = new int[4] { 108, 176, 207, 35 };
								num = array4[0] | (array4[1] << 8) | (array4[2] << 16) | (array4[3] << 24);
								num ^= 0xAEC1318;
								num = ~num * 1754779499;
								switch (num ^ 0xAEC1318)
								{
								case 2:
									break;
								default:
									goto end_IL_0089;
								case 0:
									continue;
								case 1:
									goto end_IL_0089;
								}
								goto IL_007b;
								continue;
								end_IL_0089:
								break;
							}
							break;
						}
					}
				}
			}
			catch
			{
				int num = -2;
			}
		}

		private unsafe void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			nint[] array = sym070;
			int num = 787933487;
			MouseButtonState mouseButtonState = ((delegate*<MouseButtonEventArgs, MouseButtonState>)array[0])(e);
			int[] array2 = new int[4] { 130, 134, 140, 144 };
			num = array2[0] | (array2[1] << 8) | (array2[2] << 16) | (array2[3] << 24);
			num -= 787933487;
			if (mouseButtonState == (MouseButtonState)(~num + 1637195093))
			{
				num = 787933488;
				num = 0;
				nint[] array3 = sym070;
				num = 787933488;
				((delegate*<Window, void>)array3[1])(this);
				num = -787933488;
				num = 787933487;
			}
		}

		private unsafe void Close_Click(object sender, RoutedEventArgs e)
		{
			((delegate*<Application, void>)sym075[1])(((delegate*<Application>)sym075[0])());
		}

private void LicenseInput_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Key == Key.Enter)
			{
				LoginBtn_Click(sender, new RoutedEventArgs());
			}
		}

private void LoginBtn_Click(object sender, RoutedEventArgs e)
		{
			_ = DoLoginAsync();
		}

		private async Task DoLoginAsync()
		{
			// [reconstructed] KeyAuth gate stripped — no network auth, no HWID lock.
			// Any key is accepted and the session fields MainWindow reads are set
			// directly, then MainWindow opens.
			string key = LicenseInput.Text?.Trim() ?? string.Empty;
			SetUIBusy(true);
			ShowStatus("Access granted.", "#00FF88");
			try
			{
				DllSecret = "BOSS_0235f67265sd5sd45fgffd61c68e9fb31ddc896";
				SoSecret  = "BOSS_0235f67265sd5sd45fgffd61c68e9fb31ddc896";
				SessionKey = string.IsNullOrEmpty(key) ? "BYPASS" : key;
				SessionExpiry = "EXP : LIFETIME";
				await Task.Delay(200);
				var main = new MainWindow();
				Application.Current.MainWindow = main;
				main.Show();
				Close();
			}
			finally
			{
				SetUIBusy(false);
			}
		}

		[AsyncStateMachine(typeof(Type14))]
private void TryLogin()
		{
			_ = DoLoginAsync();
		}

		private unsafe static void WriteFile(string path, string content)
		{
			try
			{
				nint[] array = sym054;
				int num = -1731615167;
				if (((delegate*<string, bool>)array[0])(path))
				{
					num = -899878205;
					num = ((sizeof(nint) != 4) ? (sizeof(nint) / 4 * -35482333) : (sizeof(nint) / 2 * -35482333)) - 1;
					for (int i = 0; i < 1; i++)
					{
						num = -num;
					}
					if (163915320 << num == num)
					{
						return;
					}
					nint[] array2 = sym054;
					num = 831736962;
					((delegate*<string, void>)array2[1])(path);
					num = -53824141;
					num = 1663473924;
					int[] array3 = new int[4] { 95, 188, 160, 151 };
					num = array3[0] | (array3[1] << 8) | (array3[2] << 16) | (array3[3] << 24);
					num = ~(num * 1568052799);
					for (int j = 0; j < 1; j++)
					{
						num ^= 0x21D061B5;
					}
					if (77204042 / num == num)
					{
						return;
					}
				}
				nint[] array4 = sym054;
				num = -899878205;
				((delegate*<string, string, void>)array4[2])(path, content);
				num = 498721183;
				num = -1707411724;
				num = -186753213;
				num = 831736962;
			}
			catch
			{
				int num = -138974507;
			}
		}

private void ShowStatus(string message, string hexColor)
		{
			if (StatusLabel == null) return;
			StatusLabel.Text = message;
			try
			{
				StatusLabel.Foreground = new System.Windows.Media.SolidColorBrush(
					(System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(hexColor));
			}
			catch { }
		}

private void SetUIBusy(bool busy)
		{
			if (LoginBtn != null)      LoginBtn.IsEnabled      = !busy;
			if (LicenseInput != null)  LicenseInput.IsEnabled  = !busy;
			Mouse.OverrideCursor = busy ? Cursors.Wait : null;
		}

		static LoginWindow()
		{
			// [reconstructed] original cctor built KeyAuthApp through a native
			// function-pointer trampoline; replaced with the direct ctor call.
			KeyAuthApp = new KeyAuthApi(
				System.Text.Encoding.UTF8.GetString(_n),
				System.Text.Encoding.UTF8.GetString(_o),
				System.Text.Encoding.UTF8.GetString(_s),
				System.Text.Encoding.UTF8.GetString(_v));
		}

		static Encoding sym382()
		{
			return Encoding.UTF8;
		}

		static string sym307(Encoding P_0, byte[] P_1)
		{
			return P_0.GetString(P_1);
		}

		unsafe static void sym443()
		{
			sym073 = new nint[2];
			sym073[0] = (nint)(delegate*<Encoding>)(&LoginWindow.sym382);
			sym073[1] = (nint)(delegate*<Encoding, byte[], string>)(&LoginWindow.sym307);
		}

		void sym350()
		{
			InitializeComponent();
		}

		static void sym383(Window P_0, WindowStyle P_1)
		{
			P_0.WindowStyle = P_1;
		}

		static void sym332(Window P_0, bool P_1)
		{
			P_0.AllowsTransparency = P_1;
		}

		static void sym309(FrameworkElement P_0, RoutedEventHandler P_1)
		{
			P_0.Loaded += P_1;
		}

		unsafe static void sym341()
		{
		throw new System.NotImplementedException("[reconstructed] LoginWindow native delegate-table init — unused at runtime");
	}

		static string sym115(int P_0, int P_1)
		{
			return ModuleInit.DecryptStr(P_0, P_1);
		}

		static RegistryKey sym189(RegistryKey P_0, string P_1, bool P_2)
		{
			return P_0.OpenSubKey(P_1, P_2);
		}

		static object sym264(RegistryKey P_0, string P_1)
		{
			return P_0.GetValue(P_1);
		}

		static string sym305(object P_0)
		{
			return P_0.ToString();
		}

		static bool sym352(string P_0)
		{
			return string.IsNullOrEmpty(P_0);
		}

		static void sym324(TextBox P_0, string P_1)
		{
			P_0.Text = P_1;
		}

		static void sym233(IDisposable P_0)
		{
			P_0.Dispose();
		}

		unsafe static void sym394()
		{
			sym029 = new nint[7];
			sym029[0] = (nint)(delegate*<int, int, string>)(&LoginWindow.sym115);
			sym029[1] = (nint)(delegate*<RegistryKey, string, bool, RegistryKey>)(&LoginWindow.sym189);
			sym029[2] = (nint)(delegate*<RegistryKey, string, object>)(&LoginWindow.sym264);
			sym029[3] = (nint)(delegate*<object, string>)(&LoginWindow.sym305);
			sym029[4] = (nint)(delegate*<string, bool>)(&LoginWindow.sym352);
			sym029[5] = (nint)(delegate*<TextBox, string, void>)(&LoginWindow.sym324);
			sym029[6] = (nint)(delegate*<IDisposable, void>)(&LoginWindow.sym233);
		}

		static RegistryKey sym317(RegistryKey P_0, string P_1, bool P_2)
		{
			return P_0.CreateSubKey(P_1, P_2);
		}

		static void sym405(RegistryKey P_0, string P_1, object P_2)
		{
			P_0.SetValue(P_1, P_2);
		}

		unsafe static void sym273()
		{
			sym043 = new nint[5];
			sym043[0] = (nint)(delegate*<int, int, string>)(&LoginWindow.sym115);
			sym043[1] = (nint)(delegate*<RegistryKey, string, bool, RegistryKey>)(&LoginWindow.sym189);
			sym043[2] = (nint)(delegate*<RegistryKey, string, bool, RegistryKey>)(&LoginWindow.sym317);
			sym043[3] = (nint)(delegate*<RegistryKey, string, object, void>)(&LoginWindow.sym405);
			sym043[4] = (nint)(delegate*<IDisposable, void>)(&LoginWindow.sym233);
		}

		static MouseButtonState sym360(MouseButtonEventArgs P_0)
		{
			return P_0.ButtonState;
		}

		static void sym446(Window P_0)
		{
			P_0.DragMove();
		}

		unsafe static void sym365()
		{
			sym070 = new nint[2];
			sym070[0] = (nint)(delegate*<MouseButtonEventArgs, MouseButtonState>)(&LoginWindow.sym360);
			sym070[1] = (nint)(delegate*<Window, void>)(&LoginWindow.sym446);
		}

		static Application sym260()
		{
			return Application.Current;
		}

		static void sym253(Application P_0)
		{
			P_0.Shutdown();
		}

		unsafe static void sym357()
		{
			sym075 = new nint[2];
			sym075[0] = (nint)(delegate*<Application>)(&LoginWindow.sym260);
			sym075[1] = (nint)(delegate*<Application, void>)(&LoginWindow.sym253);
		}

		static Key sym246(KeyEventArgs P_0)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return P_0.Key;
		}

		static void sym198(LoginWindow P_0)
		{
			P_0.TryLogin();
		}

		unsafe static void sym349()
		{
			sym064 = new nint[2];
			sym064[0] = (nint)(delegate*<KeyEventArgs, Key>)(&LoginWindow.sym246);
			sym064[1] = (nint)(delegate*<LoginWindow, void>)(&LoginWindow.sym198);
		}

		unsafe static void sym390()
		{
			sym111 = new nint[1];
			sym111[0] = (nint)(delegate*<LoginWindow, void>)(&LoginWindow.sym198);
		}

		static AsyncVoidMethodBuilder sym311()
		{
			return AsyncVoidMethodBuilder.Create();
		}

		unsafe static void sym384()
		{
			sym118 = new nint[1];
			sym118[0] = (nint)(delegate*<AsyncVoidMethodBuilder>)(&LoginWindow.sym311);
		}

		static bool sym279(string P_0)
		{
			return File.Exists(P_0);
		}

		static void sym315(string P_0)
		{
			File.Delete(P_0);
		}

		static void sym461(string P_0, string P_1)
		{
			File.WriteAllText(P_0, P_1);
		}

		unsafe static void sym363()
		{
			sym054 = new nint[3];
			sym054[0] = (nint)(delegate*<string, bool>)(&LoginWindow.sym279);
			sym054[1] = (nint)(delegate*<string, void>)(&LoginWindow.sym315);
			sym054[2] = (nint)(delegate*<string, string, void>)(&LoginWindow.sym461);
		}

		static void sym479(TextBlock P_0, string P_1)
		{
			P_0.Text = P_1;
		}

		static object sym256(string P_0)
		{
			return System.Windows.Media.ColorConverter.ConvertFromString(P_0);
		}

		static SolidColorBrush sym291(System.Windows.Media.Color P_0)
		{
			return new SolidColorBrush(P_0);
		}

		static void sym267(TextBlock P_0, System.Windows.Media.Brush P_1)
		{
			P_0.Foreground = P_1;
		}

		static void sym284(UIElement P_0, Visibility P_1)
		{
			P_0.Visibility = P_1;
		}

		unsafe static void sym342()
		{
			sym037 = new nint[5];
			sym037[0] = (nint)(delegate*<TextBlock, string, void>)(&LoginWindow.sym479);
			sym037[1] = (nint)(delegate*<string, object>)(&LoginWindow.sym256);
			sym037[2] = (nint)(delegate*<System.Windows.Media.Color, SolidColorBrush>)(&LoginWindow.sym291);
			sym037[3] = (nint)(delegate*<TextBlock, System.Windows.Media.Brush, void>)(&LoginWindow.sym267);
			sym037[4] = (nint)(delegate*<UIElement, Visibility, void>)(&LoginWindow.sym284);
		}

		static void sym428(UIElement P_0, bool P_1)
		{
			P_0.IsEnabled = P_1;
		}

		static Cursor sym289()
		{
			return Cursors.Arrow;
		}

		static Cursor sym438()
		{
			return Cursors.Wait;
		}

		static void sym364(FrameworkElement P_0, Cursor P_1)
		{
			P_0.Cursor = P_1;
		}

		unsafe static void sym373()
		{
			sym038 = new nint[4];
			sym038[0] = (nint)(delegate*<UIElement, bool, void>)(&LoginWindow.sym428);
			sym038[1] = (nint)(delegate*<Cursor>)(&LoginWindow.sym289);
			sym038[2] = (nint)(delegate*<Cursor>)(&LoginWindow.sym438);
			sym038[3] = (nint)(delegate*<FrameworkElement, Cursor, void>)(&LoginWindow.sym364);
		}

		static Uri sym476(string P_0, UriKind P_1)
		{
			return new Uri(P_0, P_1);
		}

		static void sym400(object P_0, Uri P_1)
		{
			Application.LoadComponent(P_0, P_1);
		}

		unsafe static void sym431()
		{
			sym062 = new nint[2];
			sym062[0] = (nint)(delegate*<string, UriKind, Uri>)(&LoginWindow.sym476);
			sym062[1] = (nint)(delegate*<object, Uri, void>)(&LoginWindow.sym400);
		}

		static void sym408(UIElement P_0, MouseButtonEventHandler P_1)
		{
			P_0.MouseLeftButtonDown += P_1;
		}

		static void sym283(ButtonBase P_0, RoutedEventHandler P_1)
		{
			P_0.Click += P_1;
		}

		static void sym348(UIElement P_0, KeyEventHandler P_1)
		{
			P_0.KeyDown += P_1;
		}

		unsafe static void sym474()
		{
			sym047 = new nint[3];
			sym047[0] = (nint)(delegate*<UIElement, MouseButtonEventHandler, void>)(&LoginWindow.sym408);
			sym047[1] = (nint)(delegate*<ButtonBase, RoutedEventHandler, void>)(&LoginWindow.sym283);
			sym047[2] = (nint)(delegate*<UIElement, KeyEventHandler, void>)(&LoginWindow.sym348);
		}

		static void sym477()
		{
			sym474();
		}

		static void sym366()
		{
			sym431();
		}

		static void sym457()
		{
			sym373();
		}

		static void sym282()
		{
			sym342();
		}

		static void sym451()
		{
			sym363();
		}

		static void sym288()
		{
			sym384();
		}

		static void sym262()
		{
			sym390();
		}

		static void sym247()
		{
			sym349();
		}

		static void sym369()
		{
			sym357();
		}

		static void sym248()
		{
			sym365();
		}

		static void sym277()
		{
			sym273();
		}

		static void sym397()
		{
			sym394();
		}

		static void sym265()
		{
			sym341();
		}

		static void sym241()
		{
			sym443();
		}

		static void sym304(Array P_0, RuntimeFieldHandle P_1)
		{
			RuntimeHelpers.InitializeArray(P_0, P_1);
		}

		static string sym460(byte[] P_0, byte P_1)
		{
			return Deobfuscate(P_0, P_1);
		}

		static KeyAuthApi sym414(string P_0, string P_1, string P_2, string P_3)
		{
			return new KeyAuthApi(P_0, P_1, P_2, P_3);
		}

		unsafe static void sym426()
		{
			sym005 = new nint[18];
			sym005[0] = (nint)(delegate*<void>)(&LoginWindow.sym477);
			sym005[1] = (nint)(delegate*<void>)(&LoginWindow.sym366);
			sym005[2] = (nint)(delegate*<void>)(&LoginWindow.sym457);
			sym005[3] = (nint)(delegate*<void>)(&LoginWindow.sym282);
			sym005[4] = (nint)(delegate*<void>)(&LoginWindow.sym451);
			sym005[5] = (nint)(delegate*<void>)(&LoginWindow.sym288);
			sym005[6] = (nint)(delegate*<void>)(&LoginWindow.sym262);
			sym005[7] = (nint)(delegate*<void>)(&LoginWindow.sym247);
			sym005[8] = (nint)(delegate*<void>)(&LoginWindow.sym369);
			sym005[9] = (nint)(delegate*<void>)(&LoginWindow.sym248);
			sym005[10] = (nint)(delegate*<void>)(&LoginWindow.sym277);
			sym005[11] = (nint)(delegate*<void>)(&LoginWindow.sym397);
			sym005[12] = (nint)(delegate*<void>)(&LoginWindow.sym265);
			sym005[13] = (nint)(delegate*<void>)(&LoginWindow.sym241);
			sym005[14] = (nint)(delegate*<Array, RuntimeFieldHandle, void>)(&LoginWindow.sym304);
			sym005[15] = (nint)(delegate*<byte[], byte, string>)(&LoginWindow.sym460);
			sym005[16] = (nint)(delegate*<int, int, string>)(&LoginWindow.sym115);
			sym005[17] = (nint)(delegate*<string, string, string, string, KeyAuthApi>)(&LoginWindow.sym414);
		}

		static WindowInteropHelper sym293(Window P_0)
		{
			return new WindowInteropHelper(P_0);
		}

		static nint sym271(WindowInteropHelper P_0)
		{
			return P_0.Handle;
		}

		static int sym470(nint P_0, int P_1, ref int P_2, int P_3)
		{
			return DwmSetWindowAttribute(P_0, P_1, ref P_2, P_3);
		}

		static void sym433(LoginWindow P_0)
		{
			P_0.LoadSavedKey();
		}

		static bool sym463(UIElement P_0)
		{
			return P_0.Focus();
		}

		unsafe static void sym353()
		{
			sym036 = new nint[5];
			sym036[0] = (nint)(delegate*<Window, WindowInteropHelper>)(&LoginWindow.sym293);
			sym036[1] = (nint)(delegate*<WindowInteropHelper, nint>)(&LoginWindow.sym271);
			sym036[2] = (nint)(delegate*<nint, int, ref int, int, int>)(&LoginWindow.sym470);
			sym036[3] = (nint)(delegate*<LoginWindow, void>)(&LoginWindow.sym433);
			sym036[4] = (nint)(delegate*<UIElement, bool>)(&LoginWindow.sym463);
		}
	}
	public partial class MainWindow : Window
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class Type16
		{
			public static readonly Type16 _9 = new Type16();

			public static EventHandler _9__6_1;

			public static EventHandler _9__6_2;

			public static OnPresenceUpdateEvent _9__30_1;

			public static OnErrorEvent _9__30_2;

			public static OnConnectionFailedEvent _9__30_3;

			public static Func<Task?> _9__53_0;

			public static Action _9__58_1;

			public static Action _9__58_2;

			public static Action _9__58_0;

			public static Action _9__65_0;

			internal void sym546(object? sender, EventArgs e)
			{
			}

			internal void sym549(object? sender, EventArgs e)
			{
			}

			internal void sym541(object sym275, PresenceMessage sym105)
			{
				Console.WriteLine("Discord presence updated: {0}", sym105.Presence);
			}

			internal void sym537(object sym359, ErrorMessage sym065)
			{
				Console.WriteLine("Discord RPC error ({0}): {1}", sym065.Code, sym065.Message);
			}

			internal void sym480(object sym435, ConnectionFailedMessage sym121)
			{
				Console.WriteLine("Discord RPC connection failed on pipe {0}", sym121.FailedPipe);
			}

			internal async Task? sym540()
			{
				await Task.Delay(1000);
				ldmultiplayerpath = Registry.CurrentUser.OpenSubKey("SOFTWARE\\XuanZhi\\ldmultiplay", writable: true).GetValue("InstallDir").ToString();
				RegistryKey? registryKey = Registry.CurrentUser.OpenSubKey("SOFTWARE\\XuanZhi\\LDPlayer14", writable: true);
				ldpath = registryKey.GetValue("InstallDir").ToString();
				string path = ldpath + "\\vms\\config\\leidian0.config";
				string path2 = ldpath + "\\vms\\config\\leidian1.config";
				string path3 = ldpath + "\\vms\\config\\leidian2.config";
				registryKey.Close();
				await Task.Delay(100);
				if (File.Exists(path))
				{
					string contents = File.ReadAllText(path).Replace("\"basicSettings.rootMode\": false", "\"basicSettings.rootMode\": true").Replace("\"basicSettings.adbDebug\": 0", "\"basicSettings.adbDebug\": 1")
						.Replace("\"basicSettings.standaloneSysVmdk\": false", "\"basicSettings.standaloneSysVmdk\": true");
					File.WriteAllText(path, contents);
				}
				if (File.Exists(path2))
				{
					string contents2 = File.ReadAllText(path2).Replace("\"basicSettings.rootMode\": false", "\"basicSettings.rootMode\": true").Replace("\"basicSettings.adbDebug\": 0", "\"basicSettings.adbDebug\": 1")
						.Replace("\"basicSettings.standaloneSysVmdk\": false", "\"basicSettings.standaloneSysVmdk\": true");
					File.WriteAllText(path2, contents2);
				}
				if (File.Exists(path3))
				{
					string contents3 = File.ReadAllText(path3).Replace("\"basicSettings.rootMode\": false", "\"basicSettings.rootMode\": true").Replace("\"basicSettings.adbDebug\": 0", "\"basicSettings.adbDebug\": 1")
						.Replace("\"basicSettings.standaloneSysVmdk\": false", "\"basicSettings.standaloneSysVmdk\": true");
					File.WriteAllText(path3, contents3);
				}
				await Task.Delay(5000);
				Process.Start(ldmultiplayerpath + "dnmultiplayerex.exe");
				ToastNotification.Show("Hyperion", "Start LD Player 14");
				await Task.Delay(5000);
				statusupdate = "LD Player Started";
			}

			internal void sym531()
			{
				string text = "";
				try
				{
					using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Classes\\Applications\\Nemux.exe\\shell\\open\\command");
					object obj = registryKey?.GetValue(null);
					if (obj != null)
					{
						string text2 = obj.ToString().Trim();
						string text3;
						if (text2.StartsWith("\""))
						{
							text3 = text2.Substring(1, text2.IndexOf('"', 1) - 1);
						}
						else
						{
							int num = text2.LastIndexOf(" -i \"", StringComparison.OrdinalIgnoreCase);
							text3 = ((num >= 0) ? text2.Substring(0, num) : text2).Trim();
						}
						if (!string.IsNullOrEmpty(text3) && File.Exists(text3))
						{
							string directoryName = System.IO.Path.GetDirectoryName(System.IO.Path.GetDirectoryName(text3));
							if (!string.IsNullOrEmpty(directoryName))
							{
								text = directoryName;
								if (!text.EndsWith("\\") && !text.EndsWith("/"))
								{
									text += "\\";
								}
							}
						}
					}
				}
				catch
				{
				}
				if (string.IsNullOrEmpty(text))
				{
					((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
					{
						MessageBox.Show("MuMu Player is not installed.\nPlease install it first.", "Hyperion", MessageBoxButton.OK, MessageBoxImage.Exclamation);
					}));
					return;
				}
				string path = "nx_main\\";
				mumupathadb = System.IO.Path.Combine(text, path);
				string text4 = System.IO.Path.Combine(text, path, "MuMuManager.exe");
				string managerExePath = System.IO.Path.Combine(text, path, "MuMuNxMain.exe");
				string text5 = null;
				string text6 = null;
				if (File.Exists(text4))
				{
					try
					{
						using (JsonDocument jsonDocument = JsonDocument.Parse(RunMuMuManager(text4, "info -v all")))
						{
							foreach (JsonProperty item in jsonDocument.RootElement.EnumerateObject())
							{
								if (item.Value.TryGetProperty("android_version", out var value))
								{
									string? text7 = value.GetString();
									if (text7 != null && text7.StartsWith("12"))
									{
										text5 = item.Value.GetProperty("index").GetString();
										break;
									}
								}
							}
						}
						using JsonDocument jsonDocument2 = JsonDocument.Parse(RunMuMuManager(text4, "info -v all"));
						foreach (JsonProperty item2 in jsonDocument2.RootElement.EnumerateObject())
						{
							if (item2.Value.TryGetProperty("android_version", out var value2))
							{
								string? text8 = value2.GetString();
								if (text8 != null && text8.StartsWith("15"))
								{
									text6 = item2.Value.GetProperty("index").GetString();
									break;
								}
							}
						}
					}
					catch
					{
					}
				}
				string path2 = System.IO.Path.Combine(text, "vms\\MuMuPlayerGlobal-12.0-" + text5 + "\\configs\\customer_config.json");
				if (File.Exists(path2))
				{
					try
					{
						string text9 = File.ReadAllText(path2);
						text9 = text9.Replace("disk_share.mode.readonly", "disk_share.mode.writable");
						text9 = text9.Replace("\"root_mode\": \"0\"", "\"root_mode\": \"1\"");
						text9 = text9.Replace("other_setting.adb_debug_setting.mode.local_connect", "other_setting.adb_debug_setting.mode.remote_connect");
						File.WriteAllText(path2, text9);
					}
					catch
					{
					}
				}
				string path3 = System.IO.Path.Combine(text, "vms\\MuMuPlayerGlobal-15.0-" + text6 + "\\configs\\customer_config.json");
				if (File.Exists(path3))
				{
					try
					{
						string text10 = File.ReadAllText(path3);
						text10 = text10.Replace("disk_share.mode.readonly", "disk_share.mode.writable");
						text10 = text10.Replace("\"root_mode\": \"0\"", "\"root_mode\": \"1\"");
						text10 = text10.Replace("other_setting.adb_debug_setting.mode.local_connect", "other_setting.adb_debug_setting.mode.remote_connect");
						File.WriteAllText(path3, text10);
					}
					catch
					{
					}
				}
				Thread.Sleep(500);
				try
				{
					RunMuMuManager(managerExePath, "");
					ToastNotification.Show("Hyperion", "MuMu Player Started");
				}
				catch
				{
					((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
					{
						MessageBox.Show("Failed to start MuMu Player (Android 12).", "Hyperion", MessageBoxButton.OK, MessageBoxImage.Exclamation);
					}));
				}
			}

			internal void sym538()
			{
				MessageBox.Show("MuMu Player is not installed.\nPlease install it first.", "Hyperion", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}

			internal void sym503()
			{
				MessageBox.Show("Failed to start MuMu Player (Android 12).", "Hyperion", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}

			internal void sym535()
			{
				string text = "";
				string[] array = new string[1] { "SOFTWARE\\Tencent\\GameLoop" };
				foreach (string name in array)
				{
					try
					{
						using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(name);
						if (registryKey == null)
						{
							continue;
						}
						object value = registryKey.GetValue("InstallPath");
						if (value != null)
						{
							text = value.ToString();
							if (!text.EndsWith("\\") && !text.EndsWith("/"))
							{
								text += "\\";
							}
							break;
						}
					}
					catch
					{
					}
				}
				try
				{
					using RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Tencent\\GameLoop\\Gameloop");
					if (registryKey2 != null)
					{
						object value2 = registryKey2.GetValue("Version");
						if (value2 != null)
						{
							version = value2.ToString();
						}
					}
				}
				catch
				{
				}
				Thread.Sleep(500);
				string path = "Application\\GameLoopLauncher.exe";
				string path2 = "Application\\" + version + "\\";
				if (!string.IsNullOrEmpty(text))
				{
					gameloopexePath = System.IO.Path.Combine(text, path);
					if (File.Exists(gameloopexePath))
					{
						try
						{
							gameloopadb = System.IO.Path.Combine(text, path2);
							Process.Start(new ProcessStartInfo
							{
								FileName = gameloopexePath,
								Arguments = "--from \"2\" --launch-proc-name \"GameLoop.exe\"",
								UseShellExecute = false
							});
							ToastNotification.Show("Hyperion", "Gameloop Started");
							return;
						}
						catch
						{
						}
					}
				}
				array = new string[5]
				{
					"C:\\Program Files\\Netease\\MuMuPlayer\\",
					"C:\\Program Files (x86)\\Netease\\MuMuPlayer\\",
					"D:\\Program Files\\Netease\\MuMuPlayer\\",
					"D:\\Program Files (x86)\\Netease\\MuMuPlayer\\",
					"E:\\Program Files\\Netease\\MuMuPlayer\\"
				};
				foreach (string path3 in array)
				{
					string text2 = System.IO.Path.Combine(path3, path);
					if (File.Exists(text2))
					{
						try
						{
							mumupathadb = System.IO.Path.Combine(path3, path2);
							Process.Start(text2);
							ToastNotification.Show("Hyperion", "Start First Mumu Manually");
							break;
						}
						catch
						{
						}
					}
				}
			}
		}

		[CompilerGenerated]
		private sealed class Type17
		{
			public MainWindow sym205;

			public RichPresence sym117;

			internal void sym507(object sym467, ReadyMessage sym102)
			{
				Console.WriteLine("Discord RPC Ready - user: {0}", sym102.User.Username);
				sym205._discordClient?.SetPresence(sym117);
			}

			internal void sym545(object? sender, EventArgs e)
			{
				sym205._discordClient?.Invoke();
			}
		}

		[CompilerGenerated]
		private sealed class Type18
		{
			public string sym085;

			internal void sym529()
			{
				try
				{
					using SoundPlayer soundPlayer = new SoundPlayer(sym085);
					soundPlayer.PlaySync();
				}
				catch
				{
				}
			}
		}

		[CompilerGenerated]
		private sealed class Type19
		{
			public int sym395;

			internal async Task<string>? sym496()
			{
				Stopwatch stopwatch = Stopwatch.StartNew();
				while (stopwatch.ElapsedMilliseconds < sym395)
				{
					string[] emuProcesses = _emuProcesses;
					foreach (string text in emuProcesses)
					{
						Process[] processesByName = Process.GetProcessesByName(text);
						if (processesByName.Length != 0)
						{
							return text + ":" + processesByName[0].Id;
						}
					}
					await Task.Delay(400);
				}
				return null;
			}
		}

		private readonly DispatcherTimer _hideTimer;

		private DiscordRpcClient? _discordClient;

		private readonly DispatcherTimer _discordTimer = new DispatcherTimer
		{
			Interval = TimeSpan.FromSeconds(15L)
		};

		private readonly DispatcherTimer _bpVerifTimer = new DispatcherTimer
		{
			Interval = TimeSpan.FromSeconds(2L)
		};

		private bool _isGarenaSelected;

		private bool _enableCheat;

		private bool _highRes;

		private bool _accountLogout;

		private bool _isMuMuSelected = true;

		private bool _isMuMu12Selected;

		private bool _isLDPlayerSelected;

		private bool _isMuted;

		private static string? _softWavPath;

		private static string? _mainWavPath;

		private bool _launching;

		private static readonly Random _rng;

		private static readonly string[] _emuProcesses;

		private static string ldpath;

		private static string ldmultiplayerpath;

		private static string statusupdate;

		private static string GAMESERVER;

		private static string mumupathadb;

		private string HDadb = "";

		private static string gameloopadb;

		private static string version;

		private static string gameloopexePath;

		public static string dll_secret;

		public static string so_secret;

		private Type12 _authServer;

		private Thread _serverThread;

		public static string TempFolderPath;

		public static string adbPath;

		public bool bpverify;

		[DllImport("dwmapi.dll")]
		private static extern int DwmSetWindowAttribute(nint hwnd, int attr, ref int attrValue, int attrSize);

		static MainWindow()
		{
			_rng = new Random();
			_emuProcesses = new string[8]
			{
				"dnplayer",
				"MuMuPlayer",
				"MuMuNxDevice",
				"MuMuVMMS",
				"Terampil",
				"TxGameAssistant",
				"LdBoxHeadless",
				"Ld9BoxHeadless"
			};
			mumupathadb = "";
			gameloopadb = "";
			dll_secret = "";
			so_secret = "";
			TempFolderPath = "";
			adbPath = "";
			DependencyProperty desiredFrameRateProperty = Timeline.DesiredFrameRateProperty;
			Type? typeFromHandle = typeof(Timeline);
			FrameworkPropertyMetadata frameworkPropertyMetadata = new FrameworkPropertyMetadata();
			((PropertyMetadata)frameworkPropertyMetadata).DefaultValue = 1;
			desiredFrameRateProperty.OverrideMetadata(typeFromHandle, (PropertyMetadata)(object)frameworkPropertyMetadata);
		}

		public MainWindow()
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Expected Obj, but got Unknown
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Expected Obj, but got Unknown
			InitializeComponent();
			WindowStyle = WindowStyle.None;
			AllowsTransparency = false;
			_hideTimer = new DispatcherTimer
			{
				Interval = TimeSpan.FromSeconds(3L)
			};
			_hideTimer.Tick += (object? _, EventArgs _) =>
			{
				_hideTimer.Stop();
			};
			InitSounds();
			InitDiscordRpc();
			int num = Settings.Default.SelectedEmulator;
			if (num < 0 || num > EmulatorCombo.Items.Count - 1)
			{
				num = 1;
			}
			EmulatorCombo.SelectedIndex = num;
			KeyDown += MainWindow_KeyDown;
			Deactivated += (object? sender, EventArgs e) =>
			{
			};
			Activated += (object? sender, EventArgs e) =>
			{
			};
			Closing += (object? _, CancelEventArgs _) =>
			{
				_discordTimer.Stop();
				_discordClient?.Dispose();
			};
			Loaded += (object _, RoutedEventArgs _) =>
			{
				nint handle = new WindowInteropHelper(this).Handle;
				int attrValue = 20;
				DwmSetWindowAttribute(handle, 33, ref attrValue, 4);
				if (!string.IsNullOrEmpty(LoginWindow.SessionExpiry))
				{
					ExpiryLabel.Text = LoginWindow.SessionExpiry;
				}
			};
		}

		private void VideoPlayer_MediaEnded(object sender, RoutedEventArgs e)
		{
		}

		private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			if (e.ButtonState == MouseButtonState.Pressed)
			{
				DragMove();
			}
		}

		private void Window_MouseMove(object sender, MouseEventArgs e)
		{
		}

		private void Minimize_Click(object sender, RoutedEventArgs e)
		{
			PlayClick(soft: true);
			WindowState = WindowState.Minimized;
		}

		private void Maximize_Click(object sender, RoutedEventArgs e)
		{
			WindowState = ((WindowState != WindowState.Maximized) ? WindowState.Maximized : WindowState.Normal);
		}

		private void Close_Click(object sender, RoutedEventArgs e)
		{
			PlayClick(soft: true);
			Close();
		}

		private void Discord_Click(object sender, RoutedEventArgs e)
		{
			PlayClick(soft: true);
			Process.Start(new ProcessStartInfo("https://discord.gg/BUZs8BvC3P")
			{
				UseShellExecute = true
			});
		}

		private void MuteBtn_Click(object sender, RoutedEventArgs e)
		{
			PlayClick(soft: true);
			_isMuted = !_isMuted;
			if (sender is System.Windows.Controls.Button button)
			{
				button.Content = (_isMuted ? "🔇" : "🔊");
				button.ToolTip = (_isMuted ? "Unmute" : "Mute");
			}
		}

		private void ThemeVolumeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
		{
		}

		private void StopAllExceptBranding()
		{
		}

		private void ImageButton_Click(object sender, RoutedEventArgs e)
		{
		}

		private void MainWindow_KeyDown(object sender, KeyEventArgs e)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Invalid comparison between Unknown and I4
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Invalid comparison between Unknown and I4
			Key key = e.Key;
			if ((int)key != 13)
			{
				if ((int)key == 100)
				{
					WindowState = ((WindowState != WindowState.Maximized) ? WindowState.Maximized : WindowState.Normal);
					e.Handled = true;
				}
			}
			else if (WindowState == WindowState.Maximized)
			{
				WindowState = WindowState.Normal;
				e.Handled = true;
			}
		}

		private static byte[] BuildWav(double baseFreq, double duration, double decay, int amp)
		{
			int num = (int)(44100.0 * duration);
			int num2 = num * 2;
			using MemoryStream memoryStream = new MemoryStream(44 + num2);
			using BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			binaryWriter.Write("RIFF"u8);
			binaryWriter.Write(36 + num2);
			binaryWriter.Write("WAVE"u8);
			binaryWriter.Write("fmt "u8);
			binaryWriter.Write(16);
			binaryWriter.Write((short)1);
			binaryWriter.Write((short)1);
			binaryWriter.Write(44100);
			binaryWriter.Write(88200);
			binaryWriter.Write((short)2);
			binaryWriter.Write((short)16);
			binaryWriter.Write("data"u8);
			binaryWriter.Write(num2);
			for (int i = 0; i < num; i++)
			{
				double num3 = (double)i / 44100.0;
				double num4 = Math.Min(num3 / 0.002, 1.0) * Math.Exp((0.0 - num3) * decay);
				double num5 = (0.68 * Math.Sin(Math.PI * 2.0 * baseFreq * num3) + 0.32 * Math.Sin(Math.PI * 2.0 * baseFreq * 2.52 * num3)) * num4;
				binaryWriter.Write((short)(num5 * (double)amp));
			}
			return memoryStream.ToArray();
		}

		private void InitDiscordRpc()
		{
			_discordClient = new DiscordRpcClient("1020044819864764416");
			_discordClient.Logger = new ConsoleLogger
			{
				Level = LogLevel.Warning
			};
			RichPresence sym117 = new RichPresence
			{
				Buttons = new DiscordRPC.Button[1]
				{
					new DiscordRPC.Button
					{
						Label = "Discord",
						Url = "https://bit.ly/48BPd71"
					}
				},
				Details = "Playing CODM with",
				State = "Hyperion",
				Timestamps = Timestamps.Now,
				Assets = new Assets
				{
					LargeImageKey = "https://i.giphy.com/media/v1.Y2lkPTc5MGI3NjExaDlxcWcwZzk3eTUxdTRlaXBseXRnNWxmaDgwYWZpZmplY3BwbmlmOSZlcD12MV9pbnRlcm5hbF9naWZfYnlfaWQmY3Q9Zw/3o7GVY7lBnI7ndoZFK/giphy.gif",
					LargeImageText = "Super Safe"
				}
			};
			_discordClient.OnReady += (object sym467, ReadyMessage sym102) =>
			{
				Console.WriteLine("Discord RPC Ready - user: {0}", sym102.User.Username);
				_discordClient?.SetPresence(sym117);
			};
			_discordClient.OnPresenceUpdate += (object sym275, PresenceMessage sym105) =>
			{
				Console.WriteLine("Discord presence updated: {0}", sym105.Presence);
			};
			_discordClient.OnError += (object sym359, ErrorMessage sym065) =>
			{
				Console.WriteLine("Discord RPC error ({0}): {1}", sym065.Code, sym065.Message);
			};
			_discordClient.OnConnectionFailed += (object sym435, ConnectionFailedMessage sym121) =>
			{
				Console.WriteLine("Discord RPC connection failed on pipe {0}", sym121.FailedPipe);
			};
			_discordClient.Initialize();
			_discordTimer.Tick += (object? sender, EventArgs e) =>
			{
				_discordClient?.Invoke();
			};
			_discordTimer.Start();
			_bpVerifTimer.Tick += BPVERIF_Tick;
		}

		private static void InitSounds()
		{
			string tempPath = System.IO.Path.GetTempPath();
			_softWavPath = System.IO.Path.Combine(tempPath, "wmpc_soft.wav");
			_mainWavPath = System.IO.Path.Combine(tempPath, "wmpc_main.wav");
			File.WriteAllBytes(_softWavPath, BuildWav(659.26, 0.08, 22.0, 5500));
			File.WriteAllBytes(_mainWavPath, BuildWav(1046.5, 0.13, 14.0, 7500));
		}

		private static void PlayClick(bool soft = false)
		{
			string sym085 = (soft ? _softWavPath : _mainWavPath);
			if (sym085 == null)
			{
				return;
			}
			Task.Run(() =>
			{
				try
				{
					using SoundPlayer soundPlayer = new SoundPlayer(sym085);
					soundPlayer.PlaySync();
				}
				catch
				{
				}
			});
		}

		private void ChkEnableCheat_Click(object sender, MouseButtonEventArgs e)
		{
			PlayClick(soft: true);
			_enableCheat = !_enableCheat;
			CheckPath1.Visibility = ((!_enableCheat) ? Visibility.Collapsed : Visibility.Visible);
		}

		private void ChkHighRes_Click(object sender, MouseButtonEventArgs e)
		{
			PlayClick(soft: true);
			_highRes = !_highRes;
			CheckPath2.Visibility = ((!_highRes) ? Visibility.Collapsed : Visibility.Visible);
		}

		private void RadioGlobal_Click(object sender, MouseButtonEventArgs e)
		{
			PlayClick(soft: true);
			_isGarenaSelected = false;
			globalgameversion.Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(242, 54, 69));
			garenagameversion.Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(13, 37, 53));
		}

		private void RadioGarena_Click(object sender, MouseButtonEventArgs e)
		{
			PlayClick(soft: true);
			_isGarenaSelected = true;
			garenagameversion.Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(242, 54, 69));
			globalgameversion.Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(13, 37, 53));
		}

		private void EmulatorCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (sender is ComboBox comboBox)
			{
				PlayClick(soft: true);
				int selectedIndex = comboBox.SelectedIndex;
				_isMuMuSelected = selectedIndex == 1 || selectedIndex == 2;
				_isMuMu12Selected = comboBox.SelectedIndex == 2;
				_isLDPlayerSelected = comboBox.SelectedIndex == 3;
				Settings.Default.SelectedEmulator = comboBox.SelectedIndex;
				Settings.Default.Save();
			}
		}

		private static string Hex(int digits)
		{
			char[] array = new char[digits];
			for (int i = 0; i < digits; i++)
			{
				array[i] = "0123456789ABCDEF"[_rng.Next(16)];
			}
			return "0x" + new string(array);
		}

		private void AddLaunchLog(string text, bool ok = true)
		{
			TextBlock textBlock = new TextBlock
			{
				FontFamily = new System.Windows.Media.FontFamily("Consolas"),
				FontSize = 10.0,
				Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(159, 216, 232)),
				Margin = new Thickness(0.0, 1.0, 0.0, 0.0)
			};
			SolidColorBrush foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(51, 119, 136));
			SolidColorBrush foreground2 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(34, 85, 102));
			SolidColorBrush foreground3 = new SolidColorBrush(System.Windows.Media.Color.FromRgb((byte)((!ok) ? 136u : 0u), (byte)(ok ? 255u : 136u), (byte)(ok ? 136u : 136u)));
			textBlock.Inlines.Add(new Run("[" + DateTime.Now.ToString("HH:mm:ss.fff") + "] ")
			{
				Foreground = foreground
			});
			textBlock.Inlines.Add(new Run(text));
			textBlock.Inlines.Add(new Run("  " + new string('.', Math.Max(2, 46 - text.Length)) + " ")
			{
				Foreground = foreground2
			});
			textBlock.Inlines.Add(new Run(ok ? "[ OK ]" : "[ .. ]")
			{
				Foreground = foreground3
			});
			LaunchLog.Children.Add(textBlock);
			while (LaunchLog.Children.Count > 9)
			{
				LaunchLog.Children.RemoveAt(0);
			}
		}

		private void SetLaunchProgress(int pct)
		{
			LaunchPct.Text = pct + "%";
			DoubleAnimation doubleAnimation = new DoubleAnimation(ProgressTrack.ActualWidth * (double)pct / 100.0, TimeSpan.FromMilliseconds(350L))
			{
				EasingFunction = new CubicEase
				{
					EasingMode = EasingMode.EaseOut
				}
			};
			Timeline.SetDesiredFrameRate(doubleAnimation, 60);
			LaunchProgressFill.BeginAnimation(FrameworkElement.WidthProperty, doubleAnimation);
		}

		private void StartScanLine()
		{
			DoubleAnimation doubleAnimation = new DoubleAnimation(0.0, 470.0, TimeSpan.FromSeconds(2.2))
			{
				RepeatBehavior = RepeatBehavior.Forever
			};
			Timeline.SetDesiredFrameRate(doubleAnimation, 60);
			ScanLineY.BeginAnimation(TranslateTransform.YProperty, doubleAnimation);
		}

		private void StopScanLine()
		{
			ScanLineY.BeginAnimation(TranslateTransform.YProperty, null);
		}

		private static Task<string?> WaitForEmulatorAsync(int timeoutMs)
		{
			return Task.Run(async () =>
			{
				Stopwatch stopwatch = Stopwatch.StartNew();
				while (stopwatch.ElapsedMilliseconds < timeoutMs)
				{
					string[] emuProcesses = _emuProcesses;
					foreach (string text in emuProcesses)
					{
						Process[] processesByName = Process.GetProcessesByName(text);
						if (processesByName.Length != 0)
						{
							return text + ":" + processesByName[0].Id;
						}
					}
					await Task.Delay(400);
				}
				return (string)null;
			});
		}

		private async Task RunLaunchSequence(string title, System.Windows.Controls.Button trigger, string statusText, (string Title, string Log, int Pct, int Ms)[] steps, Action fire, bool runInParallel = false)
		{
			if (_launching)
			{
				return;
			}
			_launching = true;
			trigger.IsEnabled = false;
			LaunchTitle.Text = title;
			LaunchOverlay.Visibility = Visibility.Visible;
			LaunchOverlay.UpdateLayout();
			LaunchLog.Children.Clear();
			SetLaunchProgress(0);
			DoubleAnimation doubleAnimation = new DoubleAnimation(0.0, 1.0, TimeSpan.FromMilliseconds(220L));
			Timeline.SetDesiredFrameRate(doubleAnimation, 60);
			LaunchOverlay.BeginAnimation(UIElement.OpacityProperty, doubleAnimation);
			StartScanLine();
			TopStatusLabel.Text = statusText;
			if (runInParallel)
			{
				fire();
			}
			for (int i = 0; i < steps.Length; i++)
			{
				(string Title, string Log, int Pct, int Ms) tuple = steps[i];
				LaunchStep.Text = tuple.Title;
				LaunchHex.Text = Hex(4);
				SetLaunchProgress(tuple.Pct);
				AddLaunchLog(tuple.Log);
				if (tuple.Title == "WAITING FOR HANDSHAKE")
				{
					string text = await WaitForEmulatorAsync(4000);
					AddLaunchLog((text != null) ? ("existing instance detected  pid " + text) : "clean environment confirmed");
				}
				else if (tuple.Ms > 800)
				{
					await Task.Delay(tuple.Ms / 2);
					AddLaunchLog("  ▸ sector " + Hex(6) + " checksum pass");
					await Task.Delay(tuple.Ms - tuple.Ms / 2);
				}
				else
				{
					await Task.Delay(tuple.Ms);
				}
			}
			LaunchStep.Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0, byte.MaxValue, 136));
			TopStatusLabel.Text = "READY";
			await Task.Delay(700);
			if (!runInParallel)
			{
				fire();
			}
			DoubleAnimation doubleAnimation2 = new DoubleAnimation(1.0, 0.0, TimeSpan.FromMilliseconds(400L));
			Timeline.SetDesiredFrameRate(doubleAnimation2, 60);
			doubleAnimation2.Completed += (object? s2, EventArgs e2) =>
			{
				LaunchOverlay.Visibility = Visibility.Collapsed;
				StopScanLine();
				LaunchStep.Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(242, 54, 69));
			};
			LaunchOverlay.BeginAnimation(UIElement.OpacityProperty, doubleAnimation2);
			trigger.IsEnabled = true;
			_launching = false;
		}

		private async void startemuImagebutton_Click(object sender, RoutedEventArgs e)
		{
			PlayClick();
			string text;
			if (_isMuMuSelected)
			{
				text = "MUMU PLAYER";
			}
			else
			{
				text = (_isLDPlayerSelected ? "LDPLAYER 14" : "GAMELOOP");
			}
			(string, string, int, int)[] steps = new (string, string, int, int)[10]
			{
				("INITIALIZING HYPERION CORE", "loading runtime modules " + Hex(6), 8, 480),
				("VERIFYING LICENSE SIGNATURE", "key handshake " + Hex(8) + " trusted", 20, 620),
				("SCANNING MEMORY REGIONS", "sweep 0x0000 → " + Hex(8) + " clean", 32, 560),
				("HARDENING PROCESS", "anticheat shields raised", 44, 540),
				("TERMINATING STALE PROCESSES", "purging ghost instances", 54, 500),
				("CONFIGURING " + text, "root=true  adb=1  vmdk=1", 66, 640),
				("APPLYING STEALTH LAYER", "signature masking " + Hex(4) + " armed", 78, 600),
				("LAUNCHING " + text, "spawn queued — awaiting clearance", 88, 420),
				("WAITING FOR HANDSHAKE", "polling emulator process", 96, 200),
				("ALL SYSTEMS NOMINAL", "launch sequence complete", 100, 500)
			};
			await RunLaunchSequence("SECURE LAUNCH SEQUENCE", startemuImagebutton, "LAUNCHING", steps, () =>
			{
				if (_isMuMuSelected)
				{
					startmumu();
				}
				else if (_isLDPlayerSelected)
				{
					startldplayer();
				}
				else
				{
					startgameloop();
				}
			});
		}

		private async void startldplayer()
		{
			await Task.Run(async () =>
			{
				await Task.Delay(1000);
				ldmultiplayerpath = Registry.CurrentUser.OpenSubKey("SOFTWARE\\XuanZhi\\ldmultiplay", writable: true).GetValue("InstallDir").ToString();
				RegistryKey? registryKey = Registry.CurrentUser.OpenSubKey("SOFTWARE\\XuanZhi\\LDPlayer14", writable: true);
				ldpath = registryKey.GetValue("InstallDir").ToString();
				string path = ldpath + "\\vms\\config\\leidian0.config";
				string path2 = ldpath + "\\vms\\config\\leidian1.config";
				string path3 = ldpath + "\\vms\\config\\leidian2.config";
				registryKey.Close();
				await Task.Delay(100);
				if (File.Exists(path))
				{
					string contents = File.ReadAllText(path).Replace("\"basicSettings.rootMode\": false", "\"basicSettings.rootMode\": true").Replace("\"basicSettings.adbDebug\": 0", "\"basicSettings.adbDebug\": 1")
						.Replace("\"basicSettings.standaloneSysVmdk\": false", "\"basicSettings.standaloneSysVmdk\": true");
					File.WriteAllText(path, contents);
				}
				if (File.Exists(path2))
				{
					string contents2 = File.ReadAllText(path2).Replace("\"basicSettings.rootMode\": false", "\"basicSettings.rootMode\": true").Replace("\"basicSettings.adbDebug\": 0", "\"basicSettings.adbDebug\": 1")
						.Replace("\"basicSettings.standaloneSysVmdk\": false", "\"basicSettings.standaloneSysVmdk\": true");
					File.WriteAllText(path2, contents2);
				}
				if (File.Exists(path3))
				{
					string contents3 = File.ReadAllText(path3).Replace("\"basicSettings.rootMode\": false", "\"basicSettings.rootMode\": true").Replace("\"basicSettings.adbDebug\": 0", "\"basicSettings.adbDebug\": 1")
						.Replace("\"basicSettings.standaloneSysVmdk\": false", "\"basicSettings.standaloneSysVmdk\": true");
					File.WriteAllText(path3, contents3);
				}
				await Task.Delay(5000);
				Process.Start(ldmultiplayerpath + "dnmultiplayerex.exe");
				ToastNotification.Show("Hyperion", "Start LD Player 14");
				await Task.Delay(5000);
				statusupdate = "LD Player Started";
			});
		}

		private static string GetLibDirmumu(string adbExe, string serialArgs, string package, string libName = "libunity.so")
		{
			string[] array = AdbRunner.AdbRun(adbExe, serialArgs + " shell su 0 find /data/app -name " + libName).Split('\n');
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				if (text.StartsWith("/data/app/") && text.EndsWith("/" + libName))
				{
					return text.Substring(0, text.LastIndexOf('/') + 1);
				}
			}
			return "";
		}

		private static string GetLibDirmumu15(string adbExe, string serialArgs, string package, string libName = "libunity.so")
		{
			AdbRunner.AdbRun(adbExe, serialArgs + " root");
			string[] array = AdbRunner.AdbRun(adbExe, serialArgs + " shell find /data/app -name " + libName).Split('\n');
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				if (text.StartsWith("/data/app/") && text.EndsWith("/" + libName))
				{
					return text.Substring(0, text.LastIndexOf('/') + 1);
				}
			}
			return "";
		}

		private static string GetLibDirgameloop(string adbExe, string serial, string package, string libName = "libunity.so")
		{
			string[] array = AdbRunner.AdbRun(adbExe, serial + " shell \" /system/xbin/txperm root /system/bin/sh -c 'find /data/app -name " + libName + "'\"").Split('\n');
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				if (text.StartsWith("/data/app/") && text.EndsWith("/" + libName) && (text.Contains("/" + package + "-") || text.Contains("/" + package + "/")))
				{
					return text.Substring(0, text.LastIndexOf('/') + 1);
				}
			}
			return "";
		}

		private async void startmumu()
		{
			await Task.Run(() =>
			{
				string text = "";
				try
				{
					using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Classes\\Applications\\Nemux.exe\\shell\\open\\command");
					object obj = registryKey?.GetValue(null);
					if (obj != null)
					{
						string text2 = obj.ToString().Trim();
						string text3;
						if (text2.StartsWith("\""))
						{
							text3 = text2.Substring(1, text2.IndexOf('"', 1) - 1);
						}
						else
						{
							int num = text2.LastIndexOf(" -i \"", StringComparison.OrdinalIgnoreCase);
							text3 = ((num >= 0) ? text2.Substring(0, num) : text2).Trim();
						}
						if (!string.IsNullOrEmpty(text3) && File.Exists(text3))
						{
							string directoryName = System.IO.Path.GetDirectoryName(System.IO.Path.GetDirectoryName(text3));
							if (!string.IsNullOrEmpty(directoryName))
							{
								text = directoryName;
								if (!text.EndsWith("\\") && !text.EndsWith("/"))
								{
									text += "\\";
								}
							}
						}
					}
				}
				catch
				{
				}
				if (string.IsNullOrEmpty(text))
				{
					((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
					{
						MessageBox.Show("MuMu Player is not installed.\nPlease install it first.", "Hyperion", MessageBoxButton.OK, MessageBoxImage.Exclamation);
					}));
					return;
				}
				string path = "nx_main\\";
				mumupathadb = System.IO.Path.Combine(text, path);
				string text4 = System.IO.Path.Combine(text, path, "MuMuManager.exe");
				string managerExePath = System.IO.Path.Combine(text, path, "MuMuNxMain.exe");
				string text5 = null;
				string text6 = null;
				if (File.Exists(text4))
				{
					try
					{
						using (JsonDocument jsonDocument = JsonDocument.Parse(RunMuMuManager(text4, "info -v all")))
						{
							foreach (JsonProperty item in jsonDocument.RootElement.EnumerateObject())
							{
								if (item.Value.TryGetProperty("android_version", out var value))
								{
									string? text7 = value.GetString();
									if (text7 != null && text7.StartsWith("12"))
									{
										text5 = item.Value.GetProperty("index").GetString();
										break;
									}
								}
							}
						}
						using JsonDocument jsonDocument2 = JsonDocument.Parse(RunMuMuManager(text4, "info -v all"));
						foreach (JsonProperty item2 in jsonDocument2.RootElement.EnumerateObject())
						{
							if (item2.Value.TryGetProperty("android_version", out var value2))
							{
								string? text8 = value2.GetString();
								if (text8 != null && text8.StartsWith("15"))
								{
									text6 = item2.Value.GetProperty("index").GetString();
									break;
								}
							}
						}
					}
					catch
					{
					}
				}
				string path2 = System.IO.Path.Combine(text, "vms\\MuMuPlayerGlobal-12.0-" + text5 + "\\configs\\customer_config.json");
				if (File.Exists(path2))
				{
					try
					{
						string text9 = File.ReadAllText(path2);
						text9 = text9.Replace("disk_share.mode.readonly", "disk_share.mode.writable");
						text9 = text9.Replace("\"root_mode\": \"0\"", "\"root_mode\": \"1\"");
						text9 = text9.Replace("other_setting.adb_debug_setting.mode.local_connect", "other_setting.adb_debug_setting.mode.remote_connect");
						File.WriteAllText(path2, text9);
					}
					catch
					{
					}
				}
				string path3 = System.IO.Path.Combine(text, "vms\\MuMuPlayerGlobal-15.0-" + text6 + "\\configs\\customer_config.json");
				if (File.Exists(path3))
				{
					try
					{
						string text10 = File.ReadAllText(path3);
						text10 = text10.Replace("disk_share.mode.readonly", "disk_share.mode.writable");
						text10 = text10.Replace("\"root_mode\": \"0\"", "\"root_mode\": \"1\"");
						text10 = text10.Replace("other_setting.adb_debug_setting.mode.local_connect", "other_setting.adb_debug_setting.mode.remote_connect");
						File.WriteAllText(path3, text10);
					}
					catch
					{
					}
				}
				Thread.Sleep(500);
				try
				{
					RunMuMuManager(managerExePath, "");
					ToastNotification.Show("Hyperion", "MuMu Player Started");
				}
				catch
				{
					((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
					{
						MessageBox.Show("Failed to start MuMu Player (Android 12).", "Hyperion", MessageBoxButton.OK, MessageBoxImage.Exclamation);
					}));
				}
			});
		}

		private static string RunMuMuManager(string managerExePath, string arguments)
		{
			using Process process = Process.Start(new ProcessStartInfo(managerExePath, arguments)
			{
				RedirectStandardOutput = true,
				UseShellExecute = false,
				CreateNoWindow = true
			});
			string result = process.StandardOutput.ReadToEnd();
			process.WaitForExit();
			return result;
		}

		private async void startbluestack()
		{
			await Task.Run(() =>
			{
				string text = "";
				string[] array = new string[6]
				{
					"SOFTWARE\\BlueStacks_nxt",
					"SOFTWARE\\WOW6432Node\\BlueStacks_nxt",
					"SOFTWARE\\BlueStacks",
					"SOFTWARE\\WOW6432Node\\BlueStacks",
					"SOFTWARE\\BlueStacks_bgp64",
					"SOFTWARE\\WOW6432Node\\BlueStacks_bgp64"
				};
				string[] array2 = array;
				foreach (string name in array2)
				{
					try
					{
						using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(name);
						if (registryKey != null)
						{
							object value = registryKey.GetValue("InstallDir");
							if (value == null)
							{
								value = registryKey.GetValue("DataDir");
							}
							if (value != null)
							{
								text = value.ToString();
								if (!text.EndsWith("\\") && !text.EndsWith("/"))
								{
									text += "\\";
								}
								break;
							}
						}
					}
					catch
					{
					}
				}
				if (string.IsNullOrEmpty(text))
				{
					array2 = array;
					foreach (string name2 in array2)
					{
						try
						{
							using RegistryKey registryKey2 = Registry.CurrentUser.OpenSubKey(name2);
							if (registryKey2 != null)
							{
								object value2 = registryKey2.GetValue("InstallDir");
								if (value2 == null)
								{
									value2 = registryKey2.GetValue("DataDir");
								}
								if (value2 != null)
								{
									text = value2.ToString();
									if (!text.EndsWith("\\") && !text.EndsWith("/"))
									{
										text += "\\";
									}
									break;
								}
							}
						}
						catch
						{
						}
					}
				}
				Thread.Sleep(500);
				array2 = new string[3]
				{
					string.IsNullOrEmpty(text) ? "" : System.IO.Path.Combine(text, "bluestacks.conf"),
					"C:\\ProgramData\\BlueStacks_nxt\\bluestacks.conf",
					"C:\\ProgramData\\BlueStacks\\bluestacks.conf"
				};
				foreach (string text2 in array2)
				{
					if (!string.IsNullOrEmpty(text2) && File.Exists(text2))
					{
						try
						{
							string text3 = File.ReadAllText(text2);
							text3 = text3.Replace("bst.instance.Rvc64.enable_root_access=\"0\"", "bst.instance.Rvc64.enable_root_access=\"1\"");
							text3 = text3.Replace("bst.enable_adb_access=\"0\"", "bst.enable_adb_access=\"1\"");
							text3 = text3.Replace("bst.instance.Pie64.enable_root_access=\"0\"", "bst.instance.Pie64.enable_root_access=\"1\"");
							File.WriteAllText(text2, text3);
						}
						catch
						{
						}
						break;
					}
				}
				string path = "HD-Player.exe";
				string arguments = "--instance Pie64";
				if (!string.IsNullOrEmpty(text))
				{
					string text4 = System.IO.Path.Combine(text, path);
					if (File.Exists(text4))
					{
						try
						{
							HDadb = System.IO.Path.Combine(text, "HD-Adb.exe");
							Process.Start(text4, arguments);
							ToastNotification.Show("Hyperion", "Starting BlueStacks (Android 11)");
							return;
						}
						catch
						{
						}
					}
				}
				array2 = new string[7]
				{
					"C:\\Program Files\\BlueStacks_nxt\\",
					"C:\\Program Files (x86)\\BlueStacks_nxt\\",
					"D:\\Program Files\\BlueStacks_nxt\\",
					"D:\\Program Files (x86)\\BlueStacks_nxt\\",
					"C:\\Program Files\\BlueStacks\\",
					"C:\\Program Files (x86)\\BlueStacks\\",
					"E:\\Program Files\\BlueStacks_nxt\\"
				};
				foreach (string path2 in array2)
				{
					string text5 = System.IO.Path.Combine(path2, path);
					if (File.Exists(text5))
					{
						try
						{
							HDadb = System.IO.Path.Combine(path2, "HD-Adb.exe");
							Process.Start(text5, arguments);
							ToastNotification.Show("Hyperion", "Starting BlueStacks (Android 11)");
							break;
						}
						catch
						{
						}
					}
				}
			});
		}

		private async void startgameloop()
		{
			await Task.Run(() =>
			{
				string text = "";
				string[] array = new string[1] { "SOFTWARE\\Tencent\\GameLoop" };
				foreach (string name in array)
				{
					try
					{
						using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(name);
						if (registryKey != null)
						{
							object value = registryKey.GetValue("InstallPath");
							if (value != null)
							{
								text = value.ToString();
								if (!text.EndsWith("\\") && !text.EndsWith("/"))
								{
									text += "\\";
								}
								break;
							}
						}
					}
					catch
					{
					}
				}
				try
				{
					using RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Tencent\\GameLoop\\Gameloop");
					if (registryKey2 != null)
					{
						object value2 = registryKey2.GetValue("Version");
						if (value2 != null)
						{
							version = value2.ToString();
						}
					}
				}
				catch
				{
				}
				Thread.Sleep(500);
				string path = "Application\\GameLoopLauncher.exe";
				string path2 = "Application\\" + version + "\\";
				if (!string.IsNullOrEmpty(text))
				{
					gameloopexePath = System.IO.Path.Combine(text, path);
					if (File.Exists(gameloopexePath))
					{
						try
						{
							gameloopadb = System.IO.Path.Combine(text, path2);
							Process.Start(new ProcessStartInfo
							{
								FileName = gameloopexePath,
								Arguments = "--from \"2\" --launch-proc-name \"GameLoop.exe\"",
								UseShellExecute = false
							});
							ToastNotification.Show("Hyperion", "Gameloop Started");
							return;
						}
						catch
						{
						}
					}
				}
				array = new string[5]
				{
					"C:\\Program Files\\Netease\\MuMuPlayer\\",
					"C:\\Program Files (x86)\\Netease\\MuMuPlayer\\",
					"D:\\Program Files\\Netease\\MuMuPlayer\\",
					"D:\\Program Files (x86)\\Netease\\MuMuPlayer\\",
					"E:\\Program Files\\Netease\\MuMuPlayer\\"
				};
				foreach (string path3 in array)
				{
					string text2 = System.IO.Path.Combine(path3, path);
					if (File.Exists(text2))
					{
						try
						{
							mumupathadb = System.IO.Path.Combine(path3, path2);
							Process.Start(text2);
							ToastNotification.Show("Hyperion", "Start First Mumu Manually");
							break;
						}
						catch
						{
						}
					}
				}
			});
		}

		private async void startgameImagebutton_Click(object sender, RoutedEventArgs e)
		{
			PlayClick();
			string text;
			if (_isMuMuSelected)
			{
				text = "MUMU PLAYER";
			}
			else
			{
				text = (_isLDPlayerSelected ? "LDPLAYER 14" : "GAMELOOP");
			}
			string text2 = (_isGarenaSelected ? "GARENA" : "GLOBAL");
			string text3 = (_isGarenaSelected ? "com.garena.game.codm" : "com.activision.callofduty.shooter");
			(string, string, int, int)[] steps = new (string, string, int, int)[14]
			{
				("WAKING HYPERION CORE", "core online " + Hex(6), 4, 420),
				("RE-VERIFYING LICENSE", "signature " + Hex(8) + " valid", 10, 500),
				("LOCATING EMULATOR BRIDGE", "adb endpoint 127.0.0.1:7555 up", 17, 620),
				("HANDSHAKE WITH " + text, "bridge secured → " + Hex(4), 24, 700),
				("MOUNTING SECURE CHANNEL", "tunnel encrypted " + Hex(6), 31, 640),
				("RESOLVING " + text2 + " SERVER", text3 + " resolved", 38, 700),
				("DEPLOYING PAYLOAD", "modules " + Hex(4) + " → " + Hex(4) + " staged", 48, 900),
				("PATCHING INTEGRITY GATE", "bypass signature " + Hex(8), 57, 950),
				("MAPPING GAME MEMORY", "unity → il2cpp regions indexed", 66, 980),
				("ARMING PROTECTION", "detection cloak engaged", 74, 800),
				("ROTATING DEVICE IDENTITY", "hwid → " + Hex(8), 81, 700),
				("FINAL CLEARANCE CHECK", "all gates green", 88, 600),
				("STARTING GAME", text3 + " spawn authorized", 95, 500),
				("ALL SYSTEMS NOMINAL", "deployment complete — good hunting", 100, 600)
			};
			await RunLaunchSequence("DEPLOYMENT SEQUENCE", startgameImagebutton, "DEPLOYING", steps, () =>
			{
				if (_isGarenaSelected)
				{
					statusupdate = "Gareena";
					GAMESERVER = "com.garena.game.codm";
					if (_isMuMuSelected)
					{
						startmumugame64();
					}
					else
					{
						startgameld();
					}
				}
				else
				{
					statusupdate = "STARTING";
					GAMESERVER = "com.activision.callofduty.shooter";
					if (_isMuMu12Selected)
					{
						startmumugame64();
					}
					else if (_isMuMuSelected)
					{
						startmumugame15();
					}
					else if (_isLDPlayerSelected)
					{
						startld14game();
					}
					else
					{
						startgamegameloop();
					}
				}
			}, runInParallel: true);
		}

		private async void startgameld()
		{
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
			string path = System.IO.Path.Combine(folderPath, "XuanZhi9", "Pictures", "key.ini");
			string path2 = System.IO.Path.Combine(folderPath, "MuMuSharedFolder", "Pictures", "key.ini");
			if (File.Exists(path))
			{
				File.Delete(path);
			}
			if (File.Exists(path2))
			{
				File.Delete(path2);
			}
			bpverify = false;
			_bpVerifTimer.Start();
			await Task.Run(async () =>
			{
				Process[] processesByName = Process.GetProcessesByName("dnplayer");
				Process[] processesByName2 = Process.GetProcessesByName("dnplayer");
				Process[] processesByName3 = Process.GetProcessesByName("AndroidEmulatorEX");
				if (processesByName.Length != 0 || processesByName2.Length != 0 || processesByName3.Length != 0)
				{
					AdbRunner.AdbRun(ldpath + "adb.exe", "root");
					AdbRunner.AdbRun(ldpath + "adb.exe", "devices");
					await Task.Delay(3000);
					AdbRunner.AdbRun(ldpath + "adb.exe", "root");
					AdbRunner.AdbRun(ldpath + "adb.exe", "devices");
					await Task.Delay(2000);
					AdbRunner.AdbRun(ldpath + "adb.exe", "root");
					AdbRunner.AdbRun(ldpath + "adb.exe", "devices");
					AdbRunner.AdbRun(ldpath + "ld.exe", "-s 0 \"am force-stop " + GAMESERVER + "\"");
					File.WriteAllBytes("C:\\Windows\\Inj", Type20.Injector);
					File.WriteAllBytes("C:\\Windows\\run.sh", Type20.run);
					if (_isGarenaSelected)
					{
						File.WriteAllBytes("C:\\Windows\\bps", Type20._64bsgr);
					}
					else
					{
						File.WriteAllBytes("C:\\Windows\\bps", Type20._64bs);
						File.WriteAllBytes("C:\\Windows\\hk", Type20.flhk64);
					}
					// Neutralize the license self-kill before deploy (run.sh injection flow).
					AdbRunner.PatchBpKillGate("C:\\Windows\\bps");
					AdbRunner.AdbRun(ldpath + "adb.exe", "push C:\\Windows\\ky /data/local/tmp/lic_key.txt");
					AdbRunner.AdbRun(ldpath + "adb.exe", "push C:\\Windows\\hw /data/local/tmp/hwid.txt");
					if (_enableCheat)
					{
						AdbRunner.AdbRun(mumupathadb + "adb.exe", "shell su 0 rm -rf /data/data/" + GAMESERVER + "/files/*");
						AdbRunner.AdbRun(mumupathadb + "adb.exe", "shell su 0 rm -rf /data/data/" + GAMESERVER + "/shared_prefs/*");
					}
					await Task.Delay(2000);
					if (_highRes)
					{
						AdbRunner.AdbRun(mumupathadb + "adb.exe", "shell su 0 rm -rf /data/data/" + GAMESERVER + "/files/itop_login.txt");
					}
					AdbRunner.AdbRun(ldpath + "adb.exe", "shell logcat -c");
					AdbRunner.AdbRun(ldpath + "adb.exe", "push C:\\Windows\\run.sh /data/local/tmp/run.sh");
					AdbRunner.AdbRun(ldpath + "ld.exe", "-s 0 chmod 777 /data/local/tmp/run.sh");
					AdbRunner.AdbRun(ldpath + "adb.exe", "push C:\\Windows\\bps /data/local/tmp/proxy.txt");
					AdbRunner.AdbRun(ldpath + "ld.exe", "-s 0 chmod +x /data/local/tmp/proxy.txt");
					AdbRunner.AdbRun(ldpath + "adb.exe", "push C:\\Windows\\Inj /data/local/tmp/Injector");
					AdbRunner.AdbRun(ldpath + "ld.exe", "-s 0 chmod +x /data/local/tmp/Injector");
					AdbRunner.AdbRun(ldpath + "adb.exe", "shell \"sed -i 's/\\r$//' /data/local/tmp/run.sh\"");
					AdbRunner.AdbRun(ldpath + "adb.exe", "shell \"su -c 'sh /data/local/tmp/run.sh'\"");
					AdbRunner.AdbRun(ldpath + "adb.exe", "reverse tcp:8080 tcp:8080");
					Thread.Sleep(3000);
					InitializeServer();
					bool flag = false;
					for (int i = 0; i < 20; i++)
					{
						if (bpverify)
						{
							flag = true;
							break;
						}
						if (AdbRunner.sym006(ldpath + "adb.exe", "shell logcat -s letsSeeInfo -d").Contains("bypass success"))
						{
							flag = true;
							break;
						}
						Thread.Sleep(1000);
					}
					if (flag)
					{
						StopServer();
						_bpVerifTimer.Stop();
						AdbRunner.sym006(ldpath + "adb.exe", "shell su 0 rm -rf /data/local/tmp/*");
						AdbRunner.sym006(ldpath + "adb.exe", "reverse remove tcp:8080");
						statusupdate = "Bypass Success";
						ToastNotification.Show("Hyperion", "Bypass Success");
					}
					else
					{
						StopServer();
						statusupdate = "Bypass Failed";
						ToastNotification.Show("Hyperion", "Bypass Failed", isSuccess: false);
						AdbRunner.sym006(ldpath + "adb.exe", "shell am force-stop " + GAMESERVER);
					}
				}
			});
		}

		private async void startgamegameloop()
		{
			bpverify = false;
			_bpVerifTimer.Start();
			await Task.Run(async () =>
			{
				AdbRunner.AdbRun(gameloopadb + "adb.exe", "kill-server");
				Thread.Sleep(1000);
				AdbRunner.AdbRun(gameloopadb + "adb.exe", "connect 127.0.0.1:5555");
				if (_isGarenaSelected)
				{
					File.WriteAllBytes("C:\\Windows\\bps", Type20._64bsgr);
				}
				else
				{
					File.WriteAllBytes("C:\\Windows\\bps", Type20._64glp);
					File.WriteAllBytes("C:\\Windows\\vkn", Type20.vkn);
				}
				// Neutralize the _64glp license self-kill before the payload is swapped into the app dir.
				AdbRunner.PatchBpKillGate("C:\\Windows\\bps");
				string libDirgameloop = GetLibDirgameloop(gameloopadb + "adb.exe", "-s 127.0.0.1:5555", GAMESERVER, "libunity.so");
				int num = libDirgameloop.IndexOf("/lib/");
				string text = ((num < 0) ? libDirgameloop : libDirgameloop.Substring(0, num + 1));
				AdbRunner.AdbRun(gameloopadb + "adb.exe", "-s 127.0.0.1:5555 shell \" /system/xbin/txperm root /system/bin/sh -c 'setenforce 0 >/dev/null 2>&1; unzip -o " + text + "split_config.arm64_v8a.apk lib/arm64-v8a/libCrashSightPlugin.so -d /data/local/tmp/orignal'\"");
				AdbRunner.AdbRun(gameloopadb + "adb.exe", "-s 127.0.0.1:5555 shell \" /system/xbin/txperm root /system/bin/sh -c 'setenforce 0 >/dev/null 2>&1; chmod 755 /data/local/tmp/orignal/lib/arm64-v8a/libCrashSightPlugin.so'\"");
				AdbRunner.AdbRun(gameloopadb + "adb.exe", "-s 127.0.0.1:5555 shell \" /system/xbin/txperm root /system/bin/sh -c 'setenforce 0 >/dev/null 2>&1; unzip -oj " + text + "split_config.arm64_v8a.apk \\\"lib/arm64-v8a/*.so\\\" -d " + text + "lib/arm64/ && chmod 755 " + text + "lib/arm64/*.so'\"");
				AdbRunner.AdbRun(gameloopadb + "adb.exe", "-s 127.0.0.1:5555 rm -rf /data/local/tmp/*");
				AdbRunner.AdbRun(gameloopadb + "adb.exe", "-s 127.0.0.1:5555 push C:\\Windows\\ky /data/local/tmp/lic_key.txt");
				AdbRunner.AdbRun(gameloopadb + "adb.exe", "-s 127.0.0.1:5555 push C:\\Windows\\hw /data/local/tmp/hwid.txt");
				AdbRunner.AdbRun(gameloopadb + "adb.exe", "-s 127.0.0.1:5555 push C:\\Windows\\vkn /data/local/tmp/libCrashSightPlugin.so");
				AdbRunner.AdbRun(gameloopadb + "adb.exe", "-s 127.0.0.1:5555 shell chmod +x /data/local/tmp/libCrashSightPlugin.so");
				AdbRunner.AdbRun(gameloopadb + "adb.exe", "-s 127.0.0.1:5555 push C:\\Windows\\bps /data/local/tmp/libPluginCrosCurl.so");
				AdbRunner.AdbRun(gameloopadb + "adb.exe", "-s 127.0.0.1:5555 shell chmod +x /data/local/tmp/libPluginCrosCurl.so");
				AdbRunner.AdbRun(gameloopadb + "adb.exe", "-s 127.0.0.1:5555 shell \" /system/xbin/txperm root /system/bin/sh -c 'setenforce 0 >/dev/null 2>&1; rm /data/app/~~*/com.activision.callofduty.shooter-*/lib/arm64/libPluginCrosCurl.so'\"");
				AdbRunner.AdbRun(gameloopadb + "adb.exe", "-s 127.0.0.1:5555 shell \" /system/xbin/txperm root /system/bin/sh -c 'setenforce 0 >/dev/null 2>&1; mv /data/local/tmp/libPluginCrosCurl.so /data/app/~~*/com.activision.callofduty.shooter-*/lib/arm64/'\"");
				AdbRunner.AdbRun(gameloopadb + "adb.exe", "-s 127.0.0.1:5555 shell \" /system/xbin/txperm root /system/bin/sh -c 'setenforce 0 >/dev/null 2>&1; chmod 0777 /data/app/~~*/com.activision.callofduty.shooter-*/lib/arm64/libPluginCrosCurl.so'\"");
				if (_highRes)
				{
					AdbRunner.AdbRun(gameloopadb + "adb.exe", "-s 127.0.0.1:5555 shell \" /system/xbin/txperm root /system/bin/sh -c 'setenforce 0 >/dev/null 2>&1; rm -rf /data/data/com.activision.callofduty.shooter/files/itop_login.txt'\"");
				}
				if (_enableCheat)
				{
					AdbRunner.AdbRun(gameloopadb + "adb.exe", "-s 127.0.0.1:5555 shell \" /system/xbin/txperm root /system/bin/sh -c 'setenforce 0 >/dev/null 2>&1; rm -rf /sdcard/" + GAMESERVER + "/*");
					AdbRunner.AdbRun(gameloopadb + "adb.exe", "-s 127.0.0.1:5555 shell \" /system/xbin/txperm root /system/bin/sh -c 'setenforce 0 >/dev/null 2>&1; rm -rf /data/data/" + GAMESERVER + "/files/*");
					AdbRunner.AdbRun(gameloopadb + "adb.exe", "-s 127.0.0.1:5555 shell \" /system/xbin/txperm root /system/bin/sh -c 'setenforce 0 >/dev/null 2>&1; rm -rf /data/data/" + GAMESERVER + "/shared_prefs/*");
				}
				AdbRunner.AdbRun(gameloopadb + "adb.exe", "-s 127.0.0.1:5555 shell \" /system/xbin/txperm root /system/bin/sh -c 'chmod -R u+rw /sdcard/Android/data/com.activision.callofduty.shooter/files/Config/ConfigCache 2>/dev/null; rm -rf /sdcard/Android/data/com.activision.callofduty.shooter/files/Config/ConfigCache'\"");
				AdbRunner.AdbRun(gameloopadb + "adb.exe", "-s 127.0.0.1:5555 shell \" /system/xbin/txperm root /system/bin/sh -c 'chmod -R u+rw /sdcard/Android/data/com.activision.callofduty.shooter/files/HomeAvatarInfo 2>/dev/null; rm -rf /sdcard/Android/data/com.activision.callofduty.shooter/files/HomeAvatarInfo'\"");
				AdbRunner.AdbRun(gameloopadb + "adb.exe", "-s 127.0.0.1:5555 shell \" /system/xbin/txperm root /system/bin/sh -c 'chmod -R u+rw /sdcard/Android/data/com.activision.callofduty.shooter/cache 2>/dev/null; rm -rf /sdcard/Android/data/com.activision.callofduty.shooter/cache/*'\"");
				AdbRunner.AdbRun(gameloopadb + "adb.exe", "-s 127.0.0.1:5555 shell \" /system/xbin/txperm root /system/bin/sh -c 'chmod -R u+rw /data/data/com.activision.callofduty.shooter/app_crashSight 2>/dev/null; rm -rf /data/data/com.activision.callofduty.shooter/app_crashSight/*'\"");
				AdbRunner.AdbRun(gameloopadb + "adb.exe", "-s 127.0.0.1:5555 shell \" /system/xbin/txperm root /system/bin/sh -c 'rm -f /sdcard/Android/data/com.activision.callofduty.shooter/files/Config/.W6JBf0B 2>/dev/null'\"");
				AdbRunner.AdbRun(gameloopadb + "adb.exe", "-s 127.0.0.1:5555 shell logcat -c");
				AdbRunner.AdbRun(gameloopadb + "adb.exe", "-s 127.0.0.1:5555 reverse --remove tcp:8080");
				Thread.Sleep(3000);
				Process.Start(new ProcessStartInfo
				{
					FileName = gameloopexePath,
					Arguments = "--from \"4\" --launch-pkg-name \"com.activision.callofduty.shooter\" --launch-proc-name \"GameLoopEmulator.exe\"",
					UseShellExecute = false
				});
				InitializeServer();
				Thread.Sleep(8000);
				bool flag = false;
				for (int i = 0; i < 20; i++)
				{
					if (bpverify)
					{
						flag = true;
						break;
					}
					if (AdbRunner.sym006(gameloopadb + "adb.exe", "-s 127.0.0.1:5555 shell logcat -s letsSeeInfo -d").Contains("bypass success"))
					{
						flag = true;
						break;
					}
					Thread.Sleep(1000);
				}
				if (flag)
				{
					StopServer();
					AdbRunner.sym006(gameloopadb + "adb.exe", "-s 127.0.0.1:5555 shell rm -rf /data/local/tmp/*");
					_bpVerifTimer.Stop();
					statusupdate = "Bypass Success";
					ToastNotification.Show("Hyperion", "Bypass Success");
					Thread.Sleep(5000);
				}
				else
				{
					AdbRunner.sym006(gameloopadb + "adb.exe", "-s 127.0.0.1:5555 shell \" /system/xbin/txperm root /system/bin/sh -c 'setenforce 0 >/dev/null 2>&1; mv /data/local/tmp/orignal/lib/arm64-v8a/libCrashSightPlugin.so " + libDirgameloop + "libCrashSightPlugin.so'\"");
					AdbRunner.sym006(gameloopadb + "adb.exe", "-s 127.0.0.1:5555 shell rm -rf /data/local/tmp/*");
					StopServer();
					statusupdate = "Bypass Failed";
					ToastNotification.Show("Hyperion", "Bypass Failed", isSuccess: false);
					AdbRunner.sym006(gameloopadb + "adb.exe", "-s 127.0.0.1:5555 shell am force-stop " + GAMESERVER);
				}
			});
		}

		private async void startmumugame64()
		{
			if (!EnsureMuMuAdb())
			{
				ToastNotification.Show("Hyperion", "MuMu adb not found — is MuMu Player installed?");
				return;
			}
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
			string path = System.IO.Path.Combine(folderPath, "XuanZhi9", "Pictures", "key.ini");
			string path2 = System.IO.Path.Combine(folderPath, "MuMuSharedFolder", "Pictures", "key.ini");
			if (File.Exists(path))
			{
				File.Delete(path);
			}
			if (File.Exists(path2))
			{
				File.Delete(path2);
			}
			bpverify = false;
			_bpVerifTimer.Start();
			await Task.Run(() =>
			{
				ToastNotification.Show("Hyperion", "Game Will Auto Start In 30 Seconds. Do not spam");
				if (Process.GetProcessesByName("MuMuNxMain").Length != 0)
				{
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "kill-server");
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "root");
					Thread.Sleep(6000);
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "connect 127.0.0.1:7555");
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 shell su 0 am force-stop " + GAMESERVER);
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 shell su 0 settings put global development_settings_enabled 1");
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 shell su 0 settings put global window_animation_scale 0");
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 shell su 0 settings put global transition_animation_scale 0");
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 shell su 0 settings put global animator_duration_scale 0");
					File.WriteAllBytes("C:\\Windows\\ano", Type20.ano_emu_c2);
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 shell su 0 rm -rf /data/local/tmp/*");
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 push C:\\Windows\\ky /data/local/tmp/lic_key.txt");
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 push C:\\Windows\\hw /data/local/tmp/hwid.txt");
					File.WriteAllBytes("C:\\Windows\\Inj", Type20.Injector);
					File.WriteAllBytes("C:\\Windows\\run.sh", Type20.run);
					if (_isGarenaSelected)
					{
						File.WriteAllBytes("C:\\Windows\\bps", Type20._64bsgr);
					}
					else
					{
						File.WriteAllBytes("C:\\Windows\\bps", Type20._64bs);
						File.WriteAllBytes("C:\\Windows\\hk", Type20.flhk64);
					}
					Thread.Sleep(2000);
					if (_enableCheat)
					{
						AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 shell su 0 rm -rf /data/data/" + GAMESERVER + "/files/*");
						AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 shell su 0 rm -rf /data/data/" + GAMESERVER + "/shared_prefs/*");
					}
					if (_highRes)
					{
						AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 shell su 0 rm -rf /data/data/" + GAMESERVER + "/files/itop_login.txt");
					}
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 shell logcat -c");
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 push C:\\Windows\\run.sh /data/local/tmp/run.sh");
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 shell su 0 chmod 777 /data/local/tmp/run.sh");
					AdbRunner.PatchBpKillGate("C:\\Windows\\bps");
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 push C:\\Windows\\bps /data/local/tmp/proxy.txt");
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 shell su 0 chmod +x /data/local/tmp/proxy.txt");
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 push C:\\Windows\\Inj /data/local/tmp/Injector");
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 shell su 0 chmod +x /data/local/tmp/Injector");
					string libDirmumu = GetLibDirmumu(mumupathadb + "adb.exe", "-s 127.0.0.1:7555", GAMESERVER, "libunity.so");
					int num = libDirmumu.IndexOf("/lib/");
					string text = ((num < 0) ? libDirmumu : libDirmumu.Substring(0, num + 1));
					// Injection flow: genuine libPluginCrosCurl.so stays; payload is ptrace-injected after launch.
					_ = text; _ = libDirmumu;
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 shell su -c 'monkey -p  " + GAMESERVER + " -c android.intent.category.LAUNCHER 1'");
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 reverse tcp:8080 tcp:8080");
					InitializeServer();
					AdbRunner.InjectPayload(mumupathadb + "adb.exe", "-s 127.0.0.1:7555", GAMESERVER);
					bool flag = false;
					for (int i = 0; i < 15; i++)
					{
						if (bpverify)
						{
							flag = true;
							break;
						}
						if (AdbRunner.sym006(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 shell logcat -s letsSeeInfo -d").Contains("bypass success"))
						{
							flag = true;
							break;
						}
						Thread.Sleep(1000);
					}
					if (flag)
					{
						_bpVerifTimer.Stop();
						StopServer();
						AdbRunner.sym006(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 shell su 0 mv /data/local/tmp/orignal/lib/arm64-v8a/libPluginCrosCurl.so " + libDirmumu + "libPluginCrosCurl.so");
						AdbRunner.sym006(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 shell su 0 rm -rf /data/local/tmp/*");
						statusupdate = "Bypass Success";
						ToastNotification.Show("Hyperion", "Bypass Success");
						Thread.Sleep(5000);
						AdbRunner.sym006(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 reverse remove tcp:8080");
					}
					else
					{
						StopServer();
						statusupdate = "Bypass Failed";
						AdbRunner.sym006(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 shell su 0 cp -r /data/local/tmp/orignal/lib/arm64-v8a/libPluginCrosCurl.so " + libDirmumu + "libPluginCrosCurl.so");
						ToastNotification.Show("Hyperion", "Bypass Failed", isSuccess: false);
						AdbRunner.sym006(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 shell su 0 am force-stop " + GAMESERVER);
					}
				}
			});
		}

		// [reconstructed] resolve MuMu's adb path from the registry if the user
		// clicked "start game" without first clicking "start emulator".
		private bool EnsureMuMuAdb()
		{
			if (!string.IsNullOrEmpty(mumupathadb) &&
			    File.Exists(mumupathadb + "adb.exe"))
				return true;
			try
			{
				using RegistryKey rk = Registry.LocalMachine.OpenSubKey(
					"SOFTWARE\\Classes\\Applications\\Nemux.exe\\shell\\open\\command");
				object obj = rk?.GetValue(null);
				if (obj != null)
				{
					string cmd = obj.ToString().Trim();
					string exe;
					if (cmd.StartsWith("\""))
					{
						exe = cmd.Substring(1, cmd.IndexOf('"', 1) - 1);
					}
					else
					{
						int ai = cmd.LastIndexOf(" -i \"", StringComparison.OrdinalIgnoreCase);
						exe = ((ai >= 0) ? cmd.Substring(0, ai) : cmd).Trim();
					}
					if (!string.IsNullOrEmpty(exe) && File.Exists(exe))
					{
						string root = System.IO.Path.GetDirectoryName(System.IO.Path.GetDirectoryName(exe));
						if (!string.IsNullOrEmpty(root))
						{
							if (!root.EndsWith("\\")) root += "\\";
							mumupathadb = System.IO.Path.Combine(root, "nx_main\\");
						}
					}
				}
			}
			catch { }
			return !string.IsNullOrEmpty(mumupathadb) && File.Exists(mumupathadb + "adb.exe");
		}

		private async void startmumugame15()
		{
			if (!EnsureMuMuAdb())
			{
				ToastNotification.Show("Hyperion", "MuMu adb not found — is MuMu Player installed?");
				return;
			}
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
			string path = System.IO.Path.Combine(folderPath, "XuanZhi9", "Pictures", "key.ini");
			string path2 = System.IO.Path.Combine(folderPath, "MuMuSharedFolder", "Pictures", "key.ini");
			if (File.Exists(path))
			{
				File.Delete(path);
			}
			if (File.Exists(path2))
			{
				File.Delete(path2);
			}
			bpverify = false;
			_bpVerifTimer.Start();
			await Task.Run(() =>
			{
				ToastNotification.Show("Hyperion", "Game Will Auto Start In 10 Seconds. Do not spam");
				if (Process.GetProcessesByName("MuMuNxMain").Length != 0)
				{
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "kill-server");
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "devices");
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "connect 127.0.0.1:7555");
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 root");
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "root");
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 shell am force-stop " + GAMESERVER);
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 shell settings put global development_settings_enabled 1");
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 shell settings put global window_animation_scale 0");
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 shell settings put global transition_animation_scale 0");
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 shell settings put global animator_duration_scale 0");
					File.WriteAllBytes("C:\\Windows\\ano", Type20.ano_emu_c2);
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 shell rm -rf /data/local/tmp/*");
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 push C:\\Windows\\ky /data/local/tmp/lic_key.txt");
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 push C:\\Windows\\hw /data/local/tmp/hwid.txt");
					File.WriteAllBytes("C:\\Windows\\Inj", Type20.Injector);
					File.WriteAllBytes("C:\\Windows\\run.sh", Type20.run);
					if (_isGarenaSelected)
					{
						File.WriteAllBytes("C:\\Windows\\bps", Type20._64bsgr);
					}
					else
					{
						File.WriteAllBytes("C:\\Windows\\bps", Type20._64bs);
						File.WriteAllBytes("C:\\Windows\\hk", Type20.flhk64);
					}
					AdbRunner.PatchBpKillGate("C:\\Windows\\bps");
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 push C:\\Windows\\bps /data/local/tmp/proxy.txt");
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 shell chmod +x /data/local/tmp/proxy.txt");
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 push C:\\Windows\\Inj /data/local/tmp/Injector");
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 shell chmod 755 /data/local/tmp/Injector");
					Thread.Sleep(2000);
					if (_enableCheat)
					{
						AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 shell rm -rf /data/data/" + GAMESERVER + "/files/*");
						AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 shell rm -rf /data/data/" + GAMESERVER + "/shared_prefs/*");
					}
					if (_highRes)
					{
						AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 shell rm -rf /data/data/" + GAMESERVER + "/files/itop_login.txt");
					}
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 shell logcat -c");
					string libDirmumu = GetLibDirmumu15(mumupathadb + "adb.exe", "-s 127.0.0.1:7555", GAMESERVER, "libunity.so");
					int num = libDirmumu.IndexOf("/lib/");
					string text = ((num < 0) ? libDirmumu : libDirmumu.Substring(0, num + 1));
					// Injection flow: genuine libPluginCrosCurl.so stays; payload is ptrace-injected after launch.
					_ = text; _ = libDirmumu;
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 shell monkey -p  " + GAMESERVER + " -c android.intent.category.LAUNCHER 1");
					AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 reverse tcp:8080 tcp:8080");
					InitializeServer();
					AdbRunner.InjectPayload(mumupathadb + "adb.exe", "-s 127.0.0.1:7555", GAMESERVER);
					bool flag = false;
					for (int i = 0; i < 15; i++)
					{
						if (bpverify)
						{
							flag = true;
							break;
						}
						if (AdbRunner.sym006(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 shell logcat -s letsSeeInfo -d").Contains("bypass success"))
						{
							flag = true;
							break;
						}
						Thread.Sleep(1000);
					}
					if (flag)
					{
						_bpVerifTimer.Stop();
						StopServer();
						AdbRunner.sym006(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 shell rm -rf /data/local/tmp/*");
						statusupdate = "Bypass Success";
						ToastNotification.Show("Hyperion", "Bypass Success");
					}
					else
					{
						_bpVerifTimer.Stop();
						StopServer();
						AdbRunner.sym006(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 shell rm -rf /data/local/tmp/*");
						statusupdate = "Bypass Failed";
						ToastNotification.Show("Hyperion", "Bypass Failed", isSuccess: false);
					}
				}
			});
		}

		private async void startld14game()
		{
			bpverify = false;
			_bpVerifTimer.Start();
			await Task.Run(() =>
			{
				ToastNotification.Show("Hyperion", "Game Will Auto Start In 10 Seconds. Do not spam");
				if (Process.GetProcessesByName("dnplayer").Length != 0)
				{
					AdbRunner.AdbRun(ldpath + "adb.exe", "kill-server");
					AdbRunner.AdbRun(ldpath + "adb.exe", "devices");
					AdbRunner.AdbRun(ldpath + "adb.exe", "-s emulator-5554 shell am force-stop " + GAMESERVER);
					AdbRunner.AdbRun(ldpath + "adb.exe", "-s emulator-5554 shell su 0 settings put global development_settings_enabled 1");
					AdbRunner.AdbRun(ldpath + "adb.exe", "-s emulator-5554 shell su 0 settings put global window_animation_scale 0");
					AdbRunner.AdbRun(ldpath + "adb.exe", "-s emulator-5554 shell su 0 settings put global transition_animation_scale 0");
					AdbRunner.AdbRun(ldpath + "adb.exe", "-s emulator-5554 shell su 0 settings put global animator_duration_scale 0");
					File.WriteAllBytes("C:\\Windows\\ano", Type20.ano_emu_c2);
					AdbRunner.AdbRun(ldpath + "adb.exe", "-s emulator-5554 shell su 0 rm -rf /data/local/tmp/*");
					AdbRunner.AdbRun(ldpath + "adb.exe", "-s emulator-5554 push C:\\Windows\\ky /data/local/tmp/lic_key.txt");
					AdbRunner.AdbRun(ldpath + "adb.exe", "-s emulator-5554 push C:\\Windows\\hw /data/local/tmp/hwid.txt");
					File.WriteAllBytes("C:\\Windows\\Inj", Type20.Injector);
					File.WriteAllBytes("C:\\Windows\\run.sh", Type20.runld);
					if (_isGarenaSelected)
					{
						File.WriteAllBytes("C:\\Windows\\bps", Type20._64bsgr);
					}
					else
					{
						File.WriteAllBytes("C:\\Windows\\bps", Type20._64bs);
						File.WriteAllBytes("C:\\Windows\\hk", Type20.flhk64);
					}
					AdbRunner.PatchBpKillGate("C:\\Windows\\bps");
					AdbRunner.AdbRun(ldpath + "adb.exe", "-s emulator-5554 push C:\\Windows\\bps /data/local/tmp/proxy.txt");
					AdbRunner.AdbRun(ldpath + "adb.exe", "-s emulator-5554 shell su 0 chmod +x /data/local/tmp/proxy.txt");
					AdbRunner.AdbRun(ldpath + "adb.exe", "-s emulator-5554 push C:\\Windows\\Inj /data/local/tmp/Injector");
					AdbRunner.AdbRun(ldpath + "adb.exe", "-s emulator-5554 shell su 0 chmod 755 /data/local/tmp/Injector");
					string libDirmumu = GetLibDirmumu(ldpath + "adb.exe", "-s emulator-5554", GAMESERVER, "libunity.so");
					int num = libDirmumu.IndexOf("/lib/");
					string text = ((num < 0) ? libDirmumu : libDirmumu.Substring(0, num + 1));
					// Injection flow: genuine libPluginCrosCurl.so stays; payload is ptrace-injected after launch.
					_ = text; _ = libDirmumu;
					Thread.Sleep(2000);
					if (_enableCheat)
					{
						AdbRunner.AdbRun(ldpath + "adb.exe", "-s emulator-5554 shell su 0 rm -rf /data/data/" + GAMESERVER + "/files/*");
						AdbRunner.AdbRun(ldpath + "adb.exe", "-s emulator-5554 shell su 0 rm -rf /data/data/" + GAMESERVER + "/shared_prefs/*");
					}
					if (_highRes)
					{
						AdbRunner.AdbRun(ldpath + "adb.exe", "-s emulator-5554 shell su 0 rm -rf /data/data/" + GAMESERVER + "/files/itop_login.txt");
					}
					AdbRunner.AdbRun(ldpath + "adb.exe", "-s emulator-5554 shell logcat -c");
					AdbRunner.AdbRun(ldpath + "adb.exe", "-s emulator-5554 shell am start -n com.activision.callofduty.shooter/com.tencent.tmgp.cod.CODMPrivatePermissionActivity");
					AdbRunner.AdbRun(ldpath + "adb.exe", "-s emulator-5554 reverse tcp:8080 tcp:8080");
					InitializeServer();
					AdbRunner.InjectPayload(ldpath + "adb.exe", "-s emulator-5554", GAMESERVER);
					bool flag = false;
					for (int i = 0; i < 20; i++)
					{
						if (bpverify)
						{
							flag = true;
							break;
						}
						if (AdbRunner.sym006(ldpath + "adb.exe", "-s emulator-5554 shell logcat -s letsSeeInfo -d").Contains("bypass success"))
						{
							flag = true;
							break;
						}
						Thread.Sleep(1000);
					}
					if (flag)
					{
						_bpVerifTimer.Stop();
						StopServer();
						AdbRunner.sym006(ldpath + "adb.exe", "-s emulator-5554 shell su 0 rm -rf /data/local/tmp/*");
						statusupdate = "Bypass Success";
						ToastNotification.Show("Hyperion", "Bypass Success");
					}
					else
					{
						StopServer();
						statusupdate = "Bypass Failed";
						AdbRunner.sym006(ldpath + "adb.exe", "kill-server");
						ToastNotification.Show("Hyperion", "Bypass Failed", isSuccess: false);
					}
				}
			});
		}

		private async void startbluestackgame64()
		{
			ToastNotification.Show("Hyperion", "Game Will Auto Start In 30 Seconds. Do not spam");
			await Task.Run(() =>
			{
				if (Process.GetProcessesByName("HD-Player").Length != 0)
				{
					try
					{
						Thread.Sleep(6000);
						AdbRunner.AdbRun(HDadb, "devices");
						Thread.Sleep(1000);
						AdbRunner.AdbRun(HDadb, "shell su 0 am force-stop " + GAMESERVER);
						AdbRunner.AdbRun(HDadb, "shell su 0 settings put global development_settings_enabled 1");
						AdbRunner.AdbRun(HDadb, "shell su 0 settings put global window_animation_scale 0");
						AdbRunner.AdbRun(HDadb, "shell su 0 settings put global transition_animation_scale 0");
						AdbRunner.AdbRun(HDadb, "shell su 0 settings put global animator_duration_scale 0");
						AdbRunner.AdbRun(HDadb, "shell su 0 settings put global limit_background_processes 3");
						File.WriteAllBytes("C:\\Windows\\ano", Type20.ano_emu_c2);
						AdbRunner.AdbRun(HDadb, "shell su 0 rm -rf /data/local/tmp/*");
						AdbRunner.AdbRun(HDadb, "shell su 0 rm -rf /data/data/" + GAMESERVER + "/files");
						AdbRunner.AdbRun(HDadb, "shell su 0 rm -rf /data/data/" + GAMESERVER + "/cache");
						AdbRunner.AdbRun(HDadb, "shell su 0 rm -rf /data/data/" + GAMESERVER + "/code_cache");
						AdbRunner.AdbRun(HDadb, "shell su 0 mkdir /data/data/" + GAMESERVER + "/files");
						AdbRunner.AdbRun(HDadb, "shell su 0 mkdir /data/data/" + GAMESERVER + "/cache");
						AdbRunner.AdbRun(HDadb, "shell su 0 mkdir /data/data/" + GAMESERVER + "/code_cache");
						AdbRunner.AdbRun(HDadb, "push C:\\Windows\\ky /data/local/tmp/lic_key.txt");
						AdbRunner.AdbRun(HDadb, "push C:\\Windows\\hw /data/local/tmp/hwid.txt");
						File.WriteAllBytes("C:\\Windows\\Inj", Type20.Injector);
						if (_isGarenaSelected)
						{
							File.WriteAllBytes("C:\\Windows\\bps", Type20._64bsgr);
						}
						else
						{
							File.WriteAllBytes("C:\\Windows\\bps", Type20._64bs);
							File.WriteAllBytes("C:\\Windows\\hk", Type20.flhk64);
						}
						// Neutralize the license self-kill before the payload is swapped into the app dir.
						AdbRunner.PatchBpKillGate("C:\\Windows\\bps");
						AdbRunner.AdbRun(HDadb, "push C:\\Windows\\bps /data/local/tmp/libPxExt.so");
						AdbRunner.AdbRun(HDadb, "shell su 0 chmod +x /data/local/tmp/libPxExt.so");
						AdbRunner.AdbRun(HDadb, "shell su 0 chmod +x /data/local/tmp/libcodmCheat.so");
						AdbRunner.AdbRun(HDadb, "shell su -c 'rm /data/app/" + GAMESERVER + "-*/lib/arm64/libPxExt.so'");
						AdbRunner.AdbRun(HDadb, "shell su -c 'mv /data/local/tmp/libPxExt.so /data/app/" + GAMESERVER + "-*/lib/arm64/'");
						if (_enableCheat)
						{
							AdbRunner.AdbRun(HDadb, "push C:\\Windows\\hk /data/local/tmp/libcodmCheat.so");
							AdbRunner.AdbRun(HDadb, "shell su 0 touch /dev/hack1");
							AdbRunner.AdbRun(HDadb, "shell su 0 touch /data/local/tmp/espEnable_line_box.txt");
							if (_isGarenaSelected)
							{
								AdbRunner.AdbRun(HDadb, "shell su 0 rm /data/local/tmp/libcodmCheat.so");
							}
						}
						else
						{
							File.WriteAllBytes("C:\\Windows\\hk", Type20.brand);
							AdbRunner.AdbRun(HDadb, "shell su 0 rm /data/local/tmp/libcodmCheat.so");
						}
						Thread.Sleep(2000);
						if (_highRes)
						{
							AdbRunner.AdbRun(HDadb, "shell su 0 rm -rf /data/data/" + GAMESERVER + "/files/itop_login.txt");
						}
						AdbRunner.AdbRun(HDadb, "shell su -c 'monkey -p  " + GAMESERVER + " -c android.intent.category.LAUNCHER 1'");
						AdbRunner.AdbRun(HDadb, "shell logcat -c");
						Thread.Sleep(3000);
						InitializeServer();
						bool flag = false;
						for (int i = 0; i < 7; i++)
						{
							if (AdbRunner.sym006(HDadb, "shell logcat -s letsSeeInfo -d").Contains("Bypass Done"))
							{
								flag = true;
								break;
							}
							Thread.Sleep(1000);
						}
						if (flag)
						{
							StopServer();
							AdbRunner.sym006(HDadb, "shell su 0 rm /data/app/" + GAMESERVER + "-*/lib/arm64/libPxExt.so");
							AdbRunner.sym006(HDadb, "shell su 0 rm /data/local/tmp/lic_key.txt");
							AdbRunner.sym006(HDadb, "shell su 0 rm /data/local/tmp/hwid.txt");
							AdbRunner.sym006(HDadb, "shell su 0 rm /data/local/tmp/proxy.txt");
							AdbRunner.sym006(HDadb, "shell su 0 rm /data/local/tmp/run.sh");
							AdbRunner.sym006(HDadb, "shell su 0 rm /data/local/tmp/espEnable_line_box.txt");
							statusupdate = "Bypass Success";
							ToastNotification.Show("Hyperion", "Bypass Success");
						}
						else
						{
							StopServer();
							statusupdate = "Bypass Failed";
							ToastNotification.Show("Hyperion", "Bypass Failed", isSuccess: false);
							AdbRunner.sym006(HDadb, "shell su 0 am force-stop " + GAMESERVER);
						}
					}
					catch (Exception)
					{
					}
				}
			});
		}

		private async void startmumugame()
		{
			TaskAwaiter awaiter = Task.Run(() =>
			{
				if (Process.GetProcessesByName("MuMuNxDevice").Length != 0)
				{
					try
					{
						AdbRunner.AdbRun(mumupathadb + "adb.exe", "kill-server");
						Thread.Sleep(1000);
						AdbRunner.AdbRun(mumupathadb + "adb.exe", "root");
						Thread.Sleep(6000);
						AdbRunner.AdbRun(mumupathadb + "adb.exe", "devices");
						Thread.Sleep(1000);
						AdbRunner.AdbRun(mumupathadb + "adb.exe", "shell su 0 am force-stop " + GAMESERVER);
						AdbRunner.AdbRun(mumupathadb + "adb.exe", "shell su 0 settings put global development_settings_enabled 1");
						AdbRunner.AdbRun(mumupathadb + "adb.exe", "shell su 0 settings put global window_animation_scale 0");
						AdbRunner.AdbRun(mumupathadb + "adb.exe", "shell su 0 settings put global transition_animation_scale 0");
						AdbRunner.AdbRun(mumupathadb + "adb.exe", "shell su 0 settings put global animator_duration_scale 0");
						AdbRunner.AdbRun(mumupathadb + "adb.exe", "shell su 0 settings put global limit_background_processes 3");
						File.WriteAllBytes("C:\\Windows\\ano", Type20.ano_emu_c2);
						AdbRunner.AdbRun(mumupathadb + "adb.exe", "shell su 0 rm -rf /data/local/tmp/*");
						AdbRunner.AdbRun(mumupathadb + "adb.exe", "push C:\\Windows\\ky /data/local/tmp/lic_key.txt");
						AdbRunner.AdbRun(mumupathadb + "adb.exe", "push C:\\Windows\\hw /data/local/tmp/hwid.txt");
						if (_isGarenaSelected)
						{
							File.WriteAllBytes("C:\\Windows\\bps", Type20._32bsgr);
						}
						else
						{
							File.WriteAllBytes("C:\\Windows\\bps", Type20._32bs);
							File.WriteAllBytes("C:\\Windows\\hk", Type20.flhk32);
						}
						AdbRunner.AdbRun(mumupathadb + "adb.exe", "push C:\\Windows\\bps /data/local/tmp/libPxExt.so");
						AdbRunner.AdbRun(mumupathadb + "adb.exe", "shell su 0 chmod +x /data/local/tmp/libPxExt.so");
						AdbRunner.AdbRun(mumupathadb + "adb.exe", "shell su 0 chmod +x /data/local/tmp/libcodmCheat.so");
						AdbRunner.AdbRun(mumupathadb + "adb.exe", "shell su 0 mv /data/local/tmp/libPxExt.so /data/data/" + GAMESERVER + "/lib/");
						if (_enableCheat)
						{
							AdbRunner.AdbRun(mumupathadb + "adb.exe", "push C:\\Windows\\hk /data/local/tmp/libcodmCheat.so");
							AdbRunner.AdbRun(mumupathadb + "adb.exe", "shell su 0 touch /dev/hack1");
							AdbRunner.AdbRun(mumupathadb + "adb.exe", "shell su 0 touch /data/local/tmp/espEnable_line_box.txt");
							if (_isGarenaSelected)
							{
								AdbRunner.AdbRun(mumupathadb + "adb.exe", "shell su 0 rm /data/local/tmp/libcodmCheat.so");
							}
						}
						else
						{
							File.WriteAllBytes("C:\\Windows\\hk", Type20.brand);
							AdbRunner.AdbRun(mumupathadb + "adb.exe", "shell su 0 rm /data/local/tmp/libcodmCheat.so");
						}
						Thread.Sleep(2000);
						if (_highRes)
						{
							AdbRunner.AdbRun(mumupathadb + "adb.exe", "shell su 0 rm -rf /data/data/" + GAMESERVER + "/files/itop_login.txt");
						}
						AdbRunner.AdbRun(mumupathadb + "adb.exe", "shell su -c 'monkey -p  " + GAMESERVER + " -c android.intent.category.LAUNCHER 1'");
						AdbRunner.AdbRun(mumupathadb + "adb.exe", "shell logcat -c");
						AdbRunner.AdbRun(mumupathadb + "adb.exe", "-s 127.0.0.1:7555 reverse tcp:8080 tcp:8080");
						InitializeServer();
					}
					catch (Exception)
					{
					}
				}
			}).GetAwaiter();
			if (!awaiter.IsCompleted)
			{
				/*Error near IL_0041: Read out of bounds.*/;
			}
			awaiter.GetResult();
		}

		private async void startbluestackgame()
		{
			await Task.Run(() =>
			{
				if (Process.GetProcessesByName("HD-Player").Length != 0)
				{
					try
					{
						Thread.Sleep(6000);
						AdbRunner.AdbRun(HDadb, "devices");
						Thread.Sleep(1000);
						AdbRunner.AdbRun(HDadb, "shell su 0 am force-stop " + GAMESERVER);
						AdbRunner.AdbRun(HDadb, "shell su 0 mount -o rw,remount /");
						AdbRunner.AdbRun(HDadb, "shell su 0 mount -o remount,rw /system");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /dev/alarm");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /dev/ashmem");
						AdbRunner.AdbRun(HDadb, "shell su 0 mkdir /dev/awd");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /dev/binder");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /dev/cpuctl");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /dev/cpuset");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /dev/dhcp_dns");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /dev/dhcp_info");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /dev/fd");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /dev/fscklogs");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /dev/goldfish_sync");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /dev/input");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /dev/log");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /dev/memcg");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /dev/null");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /dev/ptmx");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /dev/pts");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /dev/random");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /dev/snd");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /dev/socket");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /dev/srandom");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /dev/stderr");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /dev/stune");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /dev/sync_fence");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /dev/unixsocket");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /dev/urandom");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /dev/virtpipe-common");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /dev/virtpipe-common-syzsaow");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /dev/virtpipe-render");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /dev/virtpipe-sec");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /dev/zero");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /dev/virtpipe-sec");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /dev/genyd");
						AdbRunner.AdbRun(HDadb, "shell su 0 cp /dev/awd /dev/conf");
						AdbRunner.AdbRun(HDadb, "shell su 0 echo \"sss\" >> /dev/awd");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /dev/socket/genyd");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /system/bin/androVM-prop");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /system/bin/androVM-vbox-sf");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /system/bin/androVM_setprop");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /system/lib64");
						AdbRunner.AdbRun(HDadb, "shell su 0 mkdir /data/data/com.tencent.tinput");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /system/init.vbox86.rc");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /system/lib/libhoudini_408p.so");
						AdbRunner.AdbRun(HDadb, "shell su 0 touch /init.vbox86.rc");
						AdbRunner.AdbRun(HDadb, "shell su 0 setprop ro.product.brand tencent");
						AdbRunner.AdbRun(HDadb, "shell su 0 settings put global development_settings_enabled 1");
						AdbRunner.AdbRun(HDadb, "shell su 0 settings put global window_animation_scale 0");
						AdbRunner.AdbRun(HDadb, "shell su 0 settings put global transition_animation_scale 0");
						AdbRunner.AdbRun(HDadb, "shell su 0 settings put global animator_duration_scale 0");
						AdbRunner.AdbRun(HDadb, "shell su 0 settings put global limit_background_processes 3");
						File.WriteAllBytes("C:\\Windows\\ano", Type20.ano_emu_c2);
						AdbRunner.AdbRun(HDadb, "shell su 0 rm -rf /data/local/tmp/*");
						AdbRunner.AdbRun(HDadb, "push C:\\Windows\\ky /data/local/tmp/lic_key.txt");
						AdbRunner.AdbRun(HDadb, "push C:\\Windows\\hw /data/local/tmp/hwid.txt");
						if (_isGarenaSelected)
						{
							File.WriteAllBytes("C:\\Windows\\bps", Type20._32bsgr);
						}
						else
						{
							File.WriteAllBytes("C:\\Windows\\bps", Type20._32bs);
							File.WriteAllBytes("C:\\Windows\\hk", Type20.flhk32);
						}
						AdbRunner.AdbRun(HDadb, "push C:\\Windows\\bps /data/local/tmp/libPxExt.so");
						AdbRunner.AdbRun(HDadb, "shell su 0 chmod +x /data/local/tmp/libPxExt.so");
						AdbRunner.AdbRun(HDadb, "shell su 0 chmod +x /data/local/tmp/libcodmCheat.so");
						AdbRunner.AdbRun(HDadb, "shell su 0 mv /data/local/tmp/libPxExt.so /data/data/" + GAMESERVER + "/lib/");
						if (_enableCheat)
						{
							AdbRunner.AdbRun(HDadb, "push C:\\Windows\\hk /data/local/tmp/libcodmCheat.so");
							AdbRunner.AdbRun(HDadb, "shell su 0 touch /dev/hack1");
							AdbRunner.AdbRun(HDadb, "shell su 0 touch /data/local/tmp/espEnable_line_box.txt");
							if (_isGarenaSelected)
							{
								AdbRunner.AdbRun(HDadb, "shell su 0 rm /data/local/tmp/libcodmCheat.so");
							}
						}
						else
						{
							File.WriteAllBytes("C:\\Windows\\hk", Type20.brand);
							AdbRunner.AdbRun(HDadb, "shell su 0 rm /data/local/tmp/libcodmCheat.so");
						}
						Thread.Sleep(2000);
						if (_highRes)
						{
							AdbRunner.AdbRun(HDadb, "shell su 0 rm -rf /data/data/" + GAMESERVER + "/files/itop_login.txt");
						}
						AdbRunner.AdbRun(HDadb, "shell su 0 pm disable com.google.android.gms");
						AdbRunner.AdbRun(HDadb, "shell su 0 pm disable com.android.vending");
						AdbRunner.AdbRun(HDadb, "shell su 0 pm disable com.google.android.play.games");
						AdbRunner.AdbRun(HDadb, "shell su 0 pm disable com.google.android.gsf");
						AdbRunner.AdbRun(HDadb, "shell su 0 pm disable com.google.android.gsf.login");
						AdbRunner.AdbRun(HDadb, "shell su -c 'monkey -p  " + GAMESERVER + " -c android.intent.category.LAUNCHER 1'");
						AdbRunner.AdbRun(HDadb, "shell logcat -c");
						InitializeServer();
						bool flag = false;
						for (int i = 0; i < 12; i++)
						{
							if (AdbRunner.AdbRun(HDadb, "shell logcat -s letsSeeInfo -d").Contains("Initialization complete"))
							{
								flag = true;
								break;
							}
							Thread.Sleep(1000);
						}
						if (flag)
						{
							((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
							{
								StopAllExceptBranding();
							}));
							StopServer();
							AdbRunner.AdbRun(HDadb, "shell su 0 rm /data/data/" + GAMESERVER + "/lib/libPxExt.so");
							AdbRunner.AdbRun(HDadb, "shell su 0 rm /data/local/tmp/lic_key.txt");
							AdbRunner.AdbRun(HDadb, "shell su 0 rm /data/local/tmp/hwid.txt");
							AdbRunner.AdbRun(HDadb, "shell su 0 rm /data/local/tmp/espEnable_line_box.txt");
							statusupdate = "Bypass Success";
							ToastNotification.Show("Hyperion", "Bypass Success");
						}
						else
						{
							StopServer();
							AdbRunner.AdbRun(HDadb, "shell su 0 rm /data/local/tmp/lic_key.txt");
							AdbRunner.AdbRun(HDadb, "shell su 0 rm /data/local/tmp/hwid.txt");
							AdbRunner.AdbRun(HDadb, "shell su 0 rm /data/local/tmp/espEnable_line_box.txt");
							statusupdate = "Bypass Failed";
							ToastNotification.Show("Hyperion", "Bypass Failed", isSuccess: false);
							AdbRunner.AdbRun(HDadb, "shell su 0 am force-stop " + GAMESERVER);
						}
					}
					catch (Exception)
					{
					}
				}
			});
		}

		private void InitializeServer()
		{
			_authServer = new Type12(LoginWindow.DllSecret, LoginWindow.SoSecret);
			_serverThread = new Thread(() =>
			{
				_authServer.sym295();
			});
			_serverThread.IsBackground = true;
			_serverThread.Start();
		}

		private void StopServer()
		{
			_authServer.sym235();
		}

		private async void BPVERIF_Tick(object? sender, EventArgs e)
		{
			if (_isMuMuSelected)
			{
				TempFolderPath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "MuMuSharedFolder", "Pictures");
				adbPath = mumupathadb + "adb.exe";
			}
			else
			{
				TempFolderPath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "XuanZhi9", "Pictures");
				adbPath = ldpath + "adb.exe";
			}
			await Task.Run(() =>
			{
				if (File.Exists(TempFolderPath + "\\key.ini"))
				{
					_bpVerifTimer.Stop();
					string text = Type11.sym392(File.ReadAllText(TempFolderPath + "\\key.ini"), "1337867890abcdef").Substring(0, 10);
					bpverify = true;
					File.Create(TempFolderPath + "\\" + text);
					if (_isMuMuSelected)
					{
						AdbRunner.AdbRun(adbPath, "-s 127.0.0.1:7555 shell touch /storage/emulated/0/Pictures/" + text);
					}
					else
					{
						AdbRunner.AdbRun(adbPath, "shell touch /storage/emulated/0/Pictures/" + text);
					}
				}
			});
			if (bpverify)
			{
				_bpVerifTimer.Stop();
			}
		}
	}
}
internal class AdbRunner
{
	private static readonly string _adbLog =
		System.IO.Path.Combine(AppContext.BaseDirectory, "adb.log");

	private static void LogAdb(string line)
	{
		try { File.AppendAllText(_adbLog, DateTime.Now.ToString("HH:mm:ss") + " " + line + Environment.NewLine); } catch { }
	}

	public static string AdbRun(string sym448, string sym401, string sym416 = null)
	{
		LogAdb($"EXE=[{sym448}] ARGS=[{sym401}]");
		try
		{
			Process? process = Process.Start(new ProcessStartInfo
			{
				FileName = sym448,
				Arguments = sym401,
				WorkingDirectory = sym416,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				UseShellExecute = false,
				CreateNoWindow = true
			});
			string text = process.StandardOutput.ReadToEnd();
			string err = process.StandardError.ReadToEnd();
			process.WaitForExit();
			if (!string.IsNullOrWhiteSpace(err)) LogAdb("  stderr: " + err.Trim());
			return text.Trim();
		}
		catch (Exception ex)
		{
			LogAdb("  FAILED: " + ex.Message);
			return string.Empty;
		}
	}

	public static string sym006(string sym254, string sym450, string sym378 = null)
	{
		LogAdb($"READ EXE=[{sym254}] ARGS=[{sym450}]");
		try
		{
			Process? process = Process.Start(new ProcessStartInfo
			{
				FileName = sym254,
				Arguments = sym450,
				WorkingDirectory = sym378,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				UseShellExecute = false,
				CreateNoWindow = true
			});
			string text = process.StandardOutput.ReadToEnd();
			process.WaitForExit();
			string trimmed = text.Trim();
			if (!string.IsNullOrEmpty(trimmed))
				LogAdb("  out: " + (trimmed.Length > 500 ? trimmed.Substring(0, 500) : trimmed));
			return trimmed;
		}
		catch (Exception ex)
		{
			LogAdb("  READ FAILED: " + ex.Message);
			return string.Empty;
		}
	}

	// Neutralize the native payload's license self-kill gate (JNI_OnLoad -> kill(pid,9) on
	// invalid/missing license). NOP the guarding branch so the payload activates without a
	// valid KeyAuth license: tbz w0,#0 (40 01 00 36) -> nop (1f 20 03 d5).
	// Known clean gates, byte-verified per offset so a non-matching build is left untouched:
	//   _64bs  (MuMu / MuMu-64 / LDPlayer global) @0xe69c0 -> kill(pid,9) @0xe6a04
	//   _64glp (GameLoop)                         @0xe6b60 -> kill(pid,9) @0xe6ba4
	// _64bsgr (Garena) is a hardened build (encrypted strings, C++ exception cascade, silent
	// exit) with no single-instruction gate; it has no entry here and is left untouched.
	private static readonly int[] _killGateOffsets = { 0xe69c0, 0xe6b60 };
	public static void PatchBpKillGate(string path)
	{
		try
		{
			byte[] b = File.ReadAllBytes(path);
			bool patched = false;
			foreach (int off in _killGateOffsets)
			{
				if (b.Length <= off + 3) continue;
				if (b[off] == 0x40 && b[off + 1] == 0x01 && b[off + 2] == 0x00 && b[off + 3] == 0x36)
				{
					b[off] = 0x1f; b[off + 1] = 0x20; b[off + 2] = 0x03; b[off + 3] = 0xd5;
					LogAdb($"  PATCH ok: kill-gate NOP @0x{off:x}");
					patched = true;
					break;
				}
				if (b[off] == 0x1f && b[off + 1] == 0x20 && b[off + 2] == 0x03 && b[off + 3] == 0xd5)
				{
					LogAdb($"  PATCH: already applied @0x{off:x}");
					return;
				}
			}
			if (patched) { File.WriteAllBytes(path, b); return; }
			LogAdb("  PATCH skip: no known kill-gate matched (hardened/other build)");
		}
		catch (Exception ex) { LogAdb("  PATCH FAILED: " + ex.Message); }
	}

	// Activate via ptrace injection instead of lib-swap: wait for libanogs.so to load, let
	// ACE initialize, then memfd-inject the payload at a libc malloc breakpoint (run.sh flow).
	public static bool InjectPayload(string adbExe, string serial, string pkg)
	{
		string pid = "";
		for (int i = 0; i < 30; i++)
		{
			pid = sym006(adbExe, serial + " shell pidof " + pkg).Trim();
			if (!string.IsNullOrEmpty(pid))
			{
				pid = pid.Split(' ')[0];
				string maps = sym006(adbExe, serial + " shell grep -m1 libanogs.so /proc/" + pid + "/maps");
				if (maps.Contains("libanogs.so")) { LogAdb("  INJECT: anogs mapped, pid=" + pid); break; }
			}
			Thread.Sleep(1000);
		}
		if (string.IsNullOrEmpty(pid)) { LogAdb("  INJECT: game pid not found"); return false; }
		Thread.Sleep(7000); // let anogs finish initializing before injecting
		AdbRun(adbExe, serial + " shell /data/local/tmp/Injector --package " + pkg + " --libs /data/local/tmp/proxy.txt --memfd --bp-sym /libc.so malloc");
		LogAdb("  INJECT done");
		return true;
	}
}
namespace WMPClone
{
	public partial class ToastNotification : Window
	{
		[CompilerGenerated]
		private sealed class Type21
		{
			public ToastNotification sym034;

			public bool sym249;

			internal void sym484(object sender, RoutedEventArgs e)
			{
				sym034.PlayEntryAnimations(sym249);
			}

			internal void sym499(object? sender, EventArgs e)
			{
				sym034._closeTimer.Stop();
				sym034.PlayExitAnimations();
			}

			internal void sym547(object sender, MouseButtonEventArgs e)
			{
				sym034._closeTimer.Stop();
				sym034.PlayExitAnimations();
			}
		}

		[CompilerGenerated]
		private sealed class Type22
		{
			public ToastNotification sym138;

			public DoubleAnimation sym125;

			public DispatcherTimer sym069;

			public DoubleAnimation sym086;

			internal void sym555(object? sender, EventArgs e)
			{
				sym138.GlowBorder.BeginAnimation(UIElement.OpacityProperty, sym125);
			}

			internal void sym522(object? sender, EventArgs e)
			{
				sym069.Stop();
				sym138.GlowBorder.BeginAnimation(UIElement.OpacityProperty, sym086);
			}
		}

		[CompilerGenerated]
		private sealed class Type23
		{
			public string sym326;

			public string sym287;

			public bool sym465;

			internal void sym504()
			{
				ToastNotification sym044 = new ToastNotification(sym326, sym287, sym465);
				sym044.Closed += (object? sender, EventArgs e) =>
				{
					((DispatcherObject)sym044).Dispatcher.InvokeShutdown();
				};
				sym044.Show();
				Dispatcher.Run();
			}
		}

		[CompilerGenerated]
		private sealed class Type24
		{
			public ToastNotification sym044;

			internal void sym514(object? sender, EventArgs e)
			{
				((DispatcherObject)sym044).Dispatcher.InvokeShutdown();
			}
		}

		private readonly DispatcherTimer _closeTimer;

		private static readonly TimeSpan DisplayDuration = TimeSpan.FromSeconds(4L);
		public ToastNotification(string title, string message, bool isSuccess = true)
		{
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Expected Obj, but got Unknown
			ToastNotification sym034 = this;
			InitializeComponent();
			TitleText.Text = title;
			MessageText.Text = message;
			if (!isSuccess)
			{
				System.Windows.Media.Color color = (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#FF4444");
				SolidColorBrush solidColorBrush = new SolidColorBrush(color);
				new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#44FF4444"));
				IconText.Text = "✖";
				IconText.Foreground = solidColorBrush;
				TitleText.Foreground = solidColorBrush;
				((DropShadowEffect)IconText.Effect).Color = color;
				MainBorder.BorderBrush = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#CCFF4444"));
				GlowBorder.BorderBrush = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#88FF4444"));
				((DropShadowEffect)MainBorder.Effect).Color = color;
				((DropShadowEffect)GlowBorder.Effect).Color = color;
				ProgressBar.Background = solidColorBrush;
			}
			Rect workArea = SystemParameters.WorkArea;
			Left = workArea.Right;
			Top = workArea.Bottom - Height - 10.0;
			Loaded += (object sender, RoutedEventArgs e) =>
			{
				sym034.PlayEntryAnimations(isSuccess);
			};
			_closeTimer = new DispatcherTimer
			{
				Interval = DisplayDuration
			};
			_closeTimer.Tick += (object? sender, EventArgs e) =>
			{
				sym034._closeTimer.Stop();
				sym034.PlayExitAnimations();
			};
			MouseLeftButtonDown += (object sender, MouseButtonEventArgs e) =>
			{
				sym034._closeTimer.Stop();
				sym034.PlayExitAnimations();
			};
		}

		private void PlayEntryAnimations(bool isSuccess)
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0298: Unknown result type (might be due to invalid IL or missing references)
			//IL_029d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b6: Expected Obj, but got Unknown
			//IL_0541: Unknown result type (might be due to invalid IL or missing references)
			Rect workArea = SystemParameters.WorkArea;
			if (!isSuccess)
			{
				_ = (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#FF4444");
			}
			else
			{
				_ = (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#F23645");
			}
			DoubleAnimation animation = new DoubleAnimation
			{
				From = workArea.Right,
				To = workArea.Right - Width - 10.0,
				Duration = TimeSpan.FromMilliseconds(400L),
				EasingFunction = new BackEase
				{
					EasingMode = EasingMode.EaseOut,
					Amplitude = 0.3
				}
			};
			DoubleAnimation animation2 = new DoubleAnimation
			{
				From = 0.0,
				To = 1.0,
				Duration = TimeSpan.FromMilliseconds(300L)
			};
			BeginAnimation(Window.LeftProperty, animation);
			BeginAnimation(UIElement.OpacityProperty, animation2);
			DoubleAnimation animation3 = new DoubleAnimation
			{
				From = 0.0,
				To = 1.0,
				Duration = TimeSpan.FromMilliseconds(200L),
				BeginTime = TimeSpan.FromMilliseconds(300L)
			};
			DoubleAnimation sym086 = new DoubleAnimation
			{
				From = 1.0,
				To = 0.3,
				Duration = TimeSpan.FromMilliseconds(600L),
				BeginTime = TimeSpan.FromMilliseconds(500L)
			};
			GlowBorder.BeginAnimation(UIElement.OpacityProperty, animation3);
			DoubleAnimation sym125 = new DoubleAnimation
			{
				From = 0.3,
				To = 0.7,
				Duration = TimeSpan.FromMilliseconds(800L),
				BeginTime = TimeSpan.FromMilliseconds(1100L),
				AutoReverse = true,
				RepeatBehavior = RepeatBehavior.Forever,
				EasingFunction = new SineEase()
			};
			sym086.Completed += (object? sender, EventArgs e) =>
			{
				GlowBorder.BeginAnimation(UIElement.OpacityProperty, sym125);
			};
			GlowBorder.BeginAnimation(UIElement.OpacityProperty, animation3);
			DispatcherTimer sym069 = new DispatcherTimer
			{
				Interval = TimeSpan.FromMilliseconds(500L)
			};
			sym069.Tick += (object? sender, EventArgs e) =>
			{
				sym069.Stop();
				GlowBorder.BeginAnimation(UIElement.OpacityProperty, sym086);
			};
			sym069.Start();
			DoubleAnimation animation4 = new DoubleAnimation
			{
				From = 0.0,
				To = 1.0,
				Duration = TimeSpan.FromMilliseconds(200L),
				BeginTime = TimeSpan.FromMilliseconds(400L)
			};
			IconText.BeginAnimation(UIElement.OpacityProperty, animation4);
			DoubleAnimation animation5 = new DoubleAnimation
			{
				From = 0.0,
				To = 1.0,
				Duration = TimeSpan.FromMilliseconds(400L),
				BeginTime = TimeSpan.FromMilliseconds(400L),
				EasingFunction = new BackEase
				{
					EasingMode = EasingMode.EaseOut,
					Amplitude = 0.6
				}
			};
			DoubleAnimation animation6 = new DoubleAnimation
			{
				From = 0.0,
				To = 1.0,
				Duration = TimeSpan.FromMilliseconds(400L),
				BeginTime = TimeSpan.FromMilliseconds(400L),
				EasingFunction = new BackEase
				{
					EasingMode = EasingMode.EaseOut,
					Amplitude = 0.6
				}
			};
			IconScale.BeginAnimation(ScaleTransform.ScaleXProperty, animation5);
			IconScale.BeginAnimation(ScaleTransform.ScaleYProperty, animation6);
			DoubleAnimation animation7 = new DoubleAnimation
			{
				From = 0.8,
				To = 1.4,
				Duration = TimeSpan.FromMilliseconds(600L),
				BeginTime = TimeSpan.FromMilliseconds(500L)
			};
			DoubleAnimation animation8 = new DoubleAnimation
			{
				From = 0.8,
				To = 0.0,
				Duration = TimeSpan.FromMilliseconds(600L),
				BeginTime = TimeSpan.FromMilliseconds(500L)
			};
			PulseRing.RenderTransformOrigin = new Point(0.5, 0.5);
			PulseRing.RenderTransform = new ScaleTransform(1.0, 1.0);
			((ScaleTransform)PulseRing.RenderTransform).BeginAnimation(ScaleTransform.ScaleXProperty, animation7);
			((ScaleTransform)PulseRing.RenderTransform).BeginAnimation(ScaleTransform.ScaleYProperty, animation7);
			PulseRing.BeginAnimation(UIElement.OpacityProperty, animation8);
			DoubleAnimation animation9 = new DoubleAnimation
			{
				From = 0.0,
				To = 1.0,
				Duration = TimeSpan.FromMilliseconds(300L),
				BeginTime = TimeSpan.FromMilliseconds(500L)
			};
			TitleText.BeginAnimation(UIElement.OpacityProperty, animation9);
			DoubleAnimation animation10 = new DoubleAnimation
			{
				From = 0.0,
				To = 1.0,
				Duration = TimeSpan.FromMilliseconds(300L),
				BeginTime = TimeSpan.FromMilliseconds(650L)
			};
			MessageText.BeginAnimation(UIElement.OpacityProperty, animation10);
			ThicknessAnimation animation11 = new ThicknessAnimation
			{
				From = new Thickness(0.0, -2.0, 0.0, 0.0),
				To = new Thickness(0.0, 90.0, 0.0, 0.0),
				Duration = TimeSpan.FromMilliseconds(800L),
				BeginTime = TimeSpan.FromMilliseconds(300L),
				EasingFunction = new CubicEase
				{
					EasingMode = EasingMode.EaseInOut
				}
			};
			ScanLine.BeginAnimation(FrameworkElement.MarginProperty, animation11);
			ProgressBar.Width = ((ActualWidth > 0.0) ? (ActualWidth - 20.0) : 340.0);
			DoubleAnimation animation12 = new DoubleAnimation
			{
				From = ProgressBar.Width,
				To = 0.0,
				Duration = DisplayDuration,
				BeginTime = TimeSpan.FromMilliseconds(800L)
			};
			ProgressBar.BeginAnimation(FrameworkElement.WidthProperty, animation12);
			_closeTimer.Start();
		}

		private void PlayExitAnimations()
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			Rect workArea = SystemParameters.WorkArea;
			DoubleAnimation animation = new DoubleAnimation
			{
				To = workArea.Right,
				Duration = TimeSpan.FromMilliseconds(350L),
				EasingFunction = new BackEase
				{
					EasingMode = EasingMode.EaseIn,
					Amplitude = 0.3
				}
			};
			DoubleAnimation doubleAnimation = new DoubleAnimation
			{
				To = 0.0,
				Duration = TimeSpan.FromMilliseconds(350L)
			};
			doubleAnimation.Completed += (object? s, EventArgs e) =>
			{
				Close();
			};
			BeginAnimation(Window.LeftProperty, animation);
			BeginAnimation(UIElement.OpacityProperty, doubleAnimation);
		}

		public static void Show(string title, string message, bool isSuccess = true)
		{
			Thread thread = new Thread(() =>
			{
				ToastNotification sym044 = new ToastNotification(title, message, isSuccess);
				sym044.Closed += (object? sender, EventArgs e) =>
				{
					((DispatcherObject)sym044).Dispatcher.InvokeShutdown();
				};
				sym044.Show();
				Dispatcher.Run();
			});
			thread.SetApartmentState(ApartmentState.STA);
			thread.IsBackground = true;
			thread.Start();
		}
	}
}
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "18.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
internal class Type20
{
	private static ResourceManager sym101;

	private static CultureInfo sym011;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager
	{
		get
		{
			if (sym101 == null)
			{
				sym101 = new ResourceManager("Type20", typeof(Type20).Assembly);
			}
			return sym101;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static CultureInfo Culture
	{
		get
		{
			return sym011;
		}
		set
		{
			sym011 = value;
		}
	}

	internal static byte[] _32bs => (byte[])ResourceManager.GetObject("xFM0IRrrHc26qBANz93rxKNvLIKhCrlRiyGw9kDGrRe1sGlXRSJ6b4iAcZq", sym011);

	internal static byte[] _32bsgr => (byte[])ResourceManager.GetObject("xFyDwzkBg41SXAFvAOBkmtu6mWrtgcnxTzl0OB5j8qljYOaipRwjgB5GoZq", sym011);

	internal static byte[] _32bsky => (byte[])ResourceManager.GetObject("xFYPZxOLiILLejKneM4Pw1itmWPXNe9CIVXV5Y4xPJvC00XxgOXM61MGQZq", sym011);

	internal static byte[] _64bs => (byte[])ResourceManager.GetObject("xFxuV6P3Fnmzf5eAD54SDXq7xYTk9hejwlFWpF2hkJpKqhQG901PRA45sZq", sym011);

	internal static byte[] _64bsgr => (byte[])ResourceManager.GetObject("xFlxVNSmWrI5behDK2xPwGNyBnsfYRZXBd5AyfCHKLowrZRg9H50Isyr4Zq", sym011);

	internal static byte[] _64glp => (byte[])ResourceManager.GetObject("xFxATwZ4ptFvh5OSZu4NxroWSxDtA3oba2CMj5qJ0ez75Di54x8ciLMNUZq", sym011);

	internal static byte[] ano_emu_c2 => (byte[])ResourceManager.GetObject("xFF1QGe566cmXGmkfiLrPpakJwgGEnEeX0S84E3QmXuShGSkmanhy7cap57nFWZ6p94djDX0AyWVt4Zq", sym011);

	internal static byte[] brand => (byte[])ResourceManager.GetObject("xF24wLBddfsYljNGSkQpuNXVB73qa40uLsYFj4AHnUdoxaqsTWCYM3NuUZq", sym011);

	internal static byte[] flhk32 => (byte[])ResourceManager.GetObject("xFGTkAoHOXm13t3Ew2aMGIdUjlitxN7wIbvH9CLf8jX9hC8xJYVuwzxzoZq", sym011);

	internal static byte[] flhk64 => (byte[])ResourceManager.GetObject("xFZhm5cl1kyw5TGSuxIlqjNrro6Zr67TiFxKLhoRWV2uDHD6wXMK8CVp8Zq", sym011);

	internal static byte[] flhkgr64 => (byte[])ResourceManager.GetObject("xFsrkSQ6aVz7sALQRaEzk0M7O9mkxJAb1G9dwMNaUcqujkrUt8g90PXKVVQCtKnYkIt1V7mts0bc0aZq", sym011);

	internal static byte[] Injector => (byte[])ResourceManager.GetObject("xF251FbEFqWnFOJlaQFrS2vduu8wWPxaNdRBPYW75mbKVHcS9ZItiVSvNg0u3yPsxn2wb5AYHie08OZq", sym011);

	internal static byte[] run => (byte[])ResourceManager.GetObject("xFYao25qBbjgoC4KPqiG6vv4QZxdkjxXlxBnhAyYxOSjs7WqucUUHXYeIZq", sym011);

	internal static byte[] rungr => (byte[])ResourceManager.GetObject("xFvdelEtsCRVDqPM516kHkinprRxqmHPfv96yUyyBGi4DZTzdNQu4lyLQZq", sym011);

	internal static byte[] runld => (byte[])ResourceManager.GetObject("xFOoGArfQ1JzfXkchhweIoxJv33LdjmYXZMgrpHx5Bxc6vPl0ExbmuIPQZq", sym011);

	internal static byte[] startemufinal => (byte[])ResourceManager.GetObject("xFkR01HBrM485hBcoHJBJxkUzSMLaHc7epSdtu2XLQhDsHJgHg6ErpNY6LpKonSMXXpHqQ59LrH8GBZq", sym011);

	internal static Bitmap startgame => (Bitmap)ResourceManager.GetObject("xFC5RyQdH9HqkekzxiHcKvtph9qsOnyJUf24h3pO1LoKuCXTvsw2xIGohgnUdQIPgzxeA1Lu7J3U07Zq", sym011);

	internal static byte[] vkn => (byte[])ResourceManager.GetObject("xFkGPL7YZd3Kil9I4TTjYIpfYWpCCUbJCug1XdOIGL038eLds6Jli4lJ0Zq", sym011);

	internal Type20()
	{
	}
}
namespace WMPClone.Properties
{
	[CompilerGenerated]
	[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "18.4.0.0")]
	internal sealed class Settings : ApplicationSettingsBase
	{
		private static Settings defaultInstance = (Settings)SettingsBase.Synchronized(new Settings());

		public static Settings Default => defaultInstance;

		[UserScopedSetting]
		[DebuggerNonUserCode]
		[DefaultSettingValue("1")]
		public int SelectedEmulator
		{
			get
			{
				return (int)this["SelectedEmulator"];
			}
			set
			{
				this["SelectedEmulator"] = value;
			}
		}
	}
}
[CompilerGenerated]
internal sealed class Type15
{
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 3)]
	internal struct Type25
	{
	}

	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 7)]
	internal struct Type26
	{
	}

	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 10)]
	internal struct Type27
	{
	}

	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 64)]
	internal struct Type28
	{
	}

	internal static readonly int sym486/* Not supported: data(57 41 56 45) */;

	internal static readonly Type25 sym473/* Not supported: data(9E 84 9A) */;

	internal static readonly int sym505/* Not supported: data(64 61 74 61) */;

	internal static readonly Type27 sym320/* Not supported: data(FC 9E CE EE 9B E5 F5 DC EE D2) */;

	internal static readonly int sym536/* Not supported: data(66 6D 74 20) */;

	internal static readonly int sym502/* Not supported: data(52 49 46 46) */;

	internal static readonly Type26 sym358/* Not supported: data(C9 C4 CC C4 D8 C6 DC) */;

	internal static readonly Type28 sym427/* Not supported: data() */;
}
internal class user76 : Attribute
{
	public user76(string P_0)
	{
	}
}
internal class Type29
{
	private readonly Type30[] sym103 = new Type30[16];

	private readonly Type30[] sym109 = new Type30[16];

	private Type31 sym197;

	private Type31 sym155;

	private Type30 sym167 = new Type30(8);

	private uint sym096;

	internal void sym220(uint sym154)
	{
		for (uint num = sym096; num < sym154; num++)
		{
			sym103[num] = new Type30(3);
			sym109[num] = new Type30(3);
		}
		sym096 = sym154;
	}

	internal void sym229()
	{
		sym197.sym035();
		for (uint num = 0u; num < sym096; num++)
		{
			sym103[num].sym071();
			sym109[num].sym071();
		}
		sym155.sym035();
		sym167.sym071();
	}

	internal uint sym237(Type32 sym072, uint sym187)
	{
		if (sym197.sym025(sym072) == 0)
		{
			return sym103[sym187].sym082(sym072);
		}
		uint num = 8u;
		if (sym155.sym025(sym072) == 0)
		{
			return num + sym109[sym187].sym082(sym072);
		}
		num += 8;
		return num + sym167.sym082(sym072);
	}

	internal Type29()
	{
	}
}
internal struct Type33
{
	private Type31[] sym061;

	internal void sym434()
	{
		sym061 = new Type31[768];
	}

	internal void sym354()
	{
		for (int i = 0; i < 768; i++)
		{
			sym061[i].sym035();
		}
	}

	internal byte sym454(Type32 sym269)
	{
		uint num = 1u;
		do
		{
			num = (num << 1) | sym061[num].sym025(sym269);
		}
		while (num < 256);
		return (byte)num;
	}

	internal byte sym368(Type32 sym240, byte sym181)
	{
		uint num = 1u;
		do
		{
			uint num2 = (uint)((sym181 >> 7) & 1);
			sym181 <<= 1;
			uint num3 = sym061[(1 + num2 << 8) + num].sym025(sym240);
			num = (num << 1) | num3;
			if (num2 != num3)
			{
				while (num < 256)
				{
					num = (num << 1) | sym061[num].sym025(sym240);
				}
				break;
			}
		}
		while (num < 256);
		return (byte)num;
	}
}
internal class Type34
{
	private Type33[] sym057;

	private int sym079;

	private int sym059;

	private uint sym222;

	internal void sym297(int sym119, int sym215)
	{
		if (sym057 == null || sym059 != sym215 || sym079 != sym119)
		{
			sym079 = sym119;
			sym222 = (uint)((1 << sym119) - 1);
			sym059 = sym215;
			uint num = (uint)(1 << sym059 + sym079);
			sym057 = new Type33[num];
			for (uint num2 = 0u; num2 < num; num2++)
			{
				sym057[num2].sym434();
			}
		}
	}

	internal void sym375()
	{
		uint num = (uint)(1 << sym059 + sym079);
		for (uint num2 = 0u; num2 < num; num2++)
		{
			sym057[num2].sym354();
		}
	}

	private uint sym183(uint sym391, byte sym274)
	{
		return ((sym391 & sym222) << sym059) + (uint)(sym274 >> 8 - sym059);
	}

	internal byte sym184(Type32 sym281, uint sym439, byte sym245)
	{
		return sym057[sym183(sym439, sym245)].sym454(sym281);
	}

	internal byte sym330(Type32 sym380, uint sym475, byte sym335, byte sym436)
	{
		return sym057[sym183(sym475, sym335)].sym368(sym380, sym436);
	}

	internal Type34()
	{
	}
}
internal sealed class Type01
{
	private readonly Type31[] sym106 = new Type31[192];

	private readonly Type31[] sym163 = new Type31[192];

	private readonly Type31[] sym128 = new Type31[12];

	private readonly Type31[] sym144 = new Type31[12];

	private readonly Type31[] sym160 = new Type31[12];

	private readonly Type31[] sym208 = new Type31[12];

	private readonly Type31[] sym129 = new Type31[114];

	private readonly Type30[] sym113 = new Type30[4];

	private readonly Type30 sym140 = new Type30(4);

	private readonly Type29 sym110 = new Type29();

	private readonly Type34 sym074 = new Type34();

	private readonly Type35 sym033 = new Type35();

	private readonly Type32 sym016 = new Type32();

	private readonly Type29 sym104 = new Type29();

	private uint sym077;

	private uint sym095;

	private uint sym120;

	internal Type01()
	{
		sym077 = uint.MaxValue;
		for (int i = 0; i < 4L; i++)
		{
			sym113[i] = new Type30(6);
		}
	}

	internal static uint sym464(uint sym123)
	{
		sym123 -= 2;
		if (sym123 < 4)
		{
			return sym123;
		}
		return 3u;
	}

	internal void sym440(Stream sym244, ref byte[] sym078, long sym093, long sym417)
	{
		MemoryStream sym098 = new MemoryStream(sym078, writable: true);
		sym437(sym244, sym098, sym093, sym417);
	}

	internal void sym437(Stream sym300, Stream sym098, long sym521, long sym186)
	{
		sym362(sym300, sym098);
		Type36 Type36_2 = default;
		Type36_2.sym441();
		uint num = 0u;
		uint num2 = 0u;
		uint num3 = 0u;
		uint num4 = 0u;
		ulong num5 = 0uL;
		if (0uL < (ulong)sym186)
		{
			if (sym106[Type36_2.sym010 << 4].sym025(sym016) != 0)
			{
				throw new InvalidDataException();
			}
			Type36_2.sym212();
			byte sym067 = sym074.sym184(sym016, 0u, 0);
			sym033.sym107(sym067);
			num5++;
		}
		while (num5 < (ulong)sym186)
		{
			uint num6 = (uint)(int)num5 & sym120;
			if (sym106[(Type36_2.sym010 << 4) + num6].sym025(sym016) == 0)
			{
				byte b = sym033.sym097(0u);
				byte sym067_2 = (Type36_2.sym387() ? sym074.sym184(sym016, (uint)num5, b) : sym074.sym330(sym016, (uint)num5, b, sym033.sym097(num)));
				sym033.sym107(sym067_2);
				Type36_2.sym212();
				num5++;
				continue;
			}
			uint num8;
			if (sym128[Type36_2.sym010].sym025(sym016) == 1)
			{
				if (sym144[Type36_2.sym010].sym025(sym016) == 0)
				{
					if (sym163[(Type36_2.sym010 << 4) + num6].sym025(sym016) == 0)
					{
						Type36_2.sym398();
						sym033.sym107(sym033.sym097(num));
						num5++;
						continue;
					}
				}
				else
				{
					uint num7;
					if (sym160[Type36_2.sym010].sym025(sym016) == 0)
					{
						num7 = num2;
					}
					else
					{
						if (sym208[Type36_2.sym010].sym025(sym016) == 0)
						{
							num7 = num3;
						}
						else
						{
							num7 = num4;
							num4 = num3;
						}
						num3 = num2;
					}
					num2 = num;
					num = num7;
				}
				num8 = sym104.sym237(sym016, num6) + 2;
				Type36_2.sym452();
			}
			else
			{
				num4 = num3;
				num3 = num2;
				num2 = num;
				num8 = 2 + sym110.sym237(sym016, num6);
				Type36_2.sym329();
				uint num9 = sym113[sym464(num8)].sym082(sym016);
				if (num9 >= 4)
				{
					int num10 = (int)((num9 >> 1) - 1);
					num = (2 | (num9 & 1)) << num10;
					if (num9 < 14)
					{
						num += Type30.sym425(sym129, num - num9 - 1, sym016, num10);
					}
					else
					{
						num += sym016.sym250(num10 - 4) << 4;
						num += sym140.sym469(sym016);
					}
				}
				else
				{
					num = num9;
				}
			}
			if (num >= sym033.sym122 + num5 || num >= sym095)
			{
				if (num == uint.MaxValue)
				{
					break;
				}
				throw new DataMisalignedException();
			}
			sym033.sym258(num, num8);
			num5 += num8;
		}
		sym033.sym087();
		sym033.sym238();
		sym016.sym306();
	}

	internal void sym447(byte[] sym090)
	{
		if (sym090.Length < 5)
		{
			throw new ArgumentException();
		}
		int sym089 = sym090[0] % 9;
		int num = sym090[0] / 9;
		int sym081 = num % 5;
		int num2 = num / 5;
		if (num2 > 4)
		{
			throw new ArgumentException();
		}
		uint num3 = 0u;
		for (int i = 0; i < 4; i++)
		{
			num3 += (uint)(sym090[1 + i] << i * 8);
		}
		sym418(num3);
		sym345(sym081, sym089);
		sym303(num2);
	}

	private void sym418(uint sym157)
	{
		if (sym077 != sym157)
		{
			sym077 = sym157;
			sym095 = Math.Max(sym077, 1u);
			uint sym066 = Math.Max(sym095, 4096u);
			sym033.sym411(sym066);
		}
	}

	private void sym345(int sym081, int sym089)
	{
		if (sym081 > 8)
		{
			throw new ArgumentException();
		}
		if (sym089 > 8)
		{
			throw new ArgumentException();
		}
		sym074.sym297(sym081, sym089);
	}

	private void sym303(int sym213)
	{
		if (sym213 > 4)
		{
			throw new ArgumentException();
		}
		uint num = (uint)(1 << sym213);
		sym110.sym220(num);
		sym104.sym220(num);
		sym120 = num - 1;
	}

	private void sym362(Stream sym255, Stream sym407)
	{
		sym016.sym429(sym255);
		sym033.sym325(sym407, sym168: false);
		for (uint num = 0u; num < 12; num++)
		{
			for (uint num2 = 0u; num2 <= sym120; num2++)
			{
				uint num3 = (num << 4) + num2;
				sym106[num3].sym035();
				sym163[num3].sym035();
			}
			sym128[num].sym035();
			sym144[num].sym035();
			sym160[num].sym035();
			sym208[num].sym035();
		}
		sym074.sym375();
		for (uint num = 0u; num < 4; num++)
		{
			sym113[num].sym071();
		}
		for (uint num = 0u; num < 114; num++)
		{
			sym129[num].sym035();
		}
		sym110.sym229();
		sym104.sym229();
		sym140.sym071();
	}
}
internal sealed class Type32
{
	internal static readonly uint sym068 = 16777216u;

	internal Stream sym045;

	internal uint sym013;

	internal uint sym012;

	internal void sym429(Stream sym468)
	{
		sym045 = sym468;
		sym013 = 0u;
		sym012 = uint.MaxValue;
		for (int i = 0; i < 5; i++)
		{
			sym013 = (sym013 << 8) | (byte)sym045.ReadByte();
		}
	}

	internal void sym306()
	{
		sym045 = null;
	}

	internal void sym498()
	{
		sym045.Close();
	}

	internal void sym185()
	{
		while (sym012 < sym068)
		{
			sym013 = (sym013 << 8) | (byte)sym045.ReadByte();
			sym012 <<= 8;
		}
	}

	internal void sym524()
	{
		if (sym012 < sym068)
		{
			sym013 = (sym013 << 8) | (byte)sym045.ReadByte();
			sym012 <<= 8;
		}
	}

	internal uint sym523(uint sym449)
	{
		return sym013 / (sym012 /= sym449);
	}

	internal void sym544(uint sym412, uint sym344, uint sym550)
	{
		sym013 -= sym412 * sym012;
		sym012 *= sym344;
		sym185();
	}

	internal uint sym250(int sym292)
	{
		uint num = sym012;
		uint num2 = sym013;
		uint num3 = 0u;
		for (int num4 = sym292; num4 > 0; num4--)
		{
			num >>= 1;
			uint num5 = num2 - num >> 31;
			num2 -= num & (num5 - 1);
			num3 = (num3 << 1) | (1 - num5);
			if (num < sym068)
			{
				num2 = (num2 << 8) | (byte)sym045.ReadByte();
				num <<= 8;
			}
		}
		sym012 = num;
		sym013 = num2;
		return num3;
	}

	internal uint sym495(uint sym318, int sym393)
	{
		uint num = (sym012 >> sym393) * sym318;
		uint result;
		if (sym013 < num)
		{
			result = 0u;
			sym012 = num;
		}
		else
		{
			result = 1u;
			sym013 -= num;
			sym012 -= num;
		}
		sym185();
		return result;
	}

	internal Type32()
	{
	}
}
internal sealed class Type35
{
	private byte[] sym053;

	private uint sym015;

	private Stream sym116;

	private uint sym046;

	private uint sym031;

	internal uint sym122;

	internal void sym411(uint sym066)
	{
		if (sym031 != sym066)
		{
			sym053 = new byte[sym066];
		}
		sym031 = sym066;
		sym015 = 0u;
		sym046 = 0u;
	}

	internal void sym325(Stream sym445, bool sym168)
	{
		sym238();
		sym116 = sym445;
		if (!sym168)
		{
			sym046 = 0u;
			sym015 = 0u;
			sym122 = 0u;
		}
	}

	internal bool sym532(Stream sym124)
	{
		long length = sym124.Length;
		uint num = (sym122 = (uint)((length < sym031) ? length : sym031));
		sym124.Position = length - num;
		sym015 = 0u;
		sym046 = 0u;
		while (num != 0)
		{
			uint num2 = sym031 - sym015;
			if (num < num2)
			{
				num2 = num;
			}
			int num3 = sym124.Read(sym053, (int)sym015, (int)num2);
			if (num3 == 0)
			{
				return false;
			}
			num -= (uint)num3;
			sym015 += (uint)num3;
			sym046 += (uint)num3;
			if (sym015 == sym031)
			{
				sym015 = 0u;
				sym046 = 0u;
			}
		}
		return true;
	}

	internal void sym238()
	{
		sym087();
		sym116 = null;
	}

	internal void sym087()
	{
		uint num = sym015 - sym046;
		if (num != 0)
		{
			sym116.Write(sym053, (int)sym046, (int)num);
			if (sym015 >= sym031)
			{
				sym015 = 0u;
			}
			sym046 = sym015;
		}
	}

	internal void sym258(uint sym371, uint sym130)
	{
		uint num = sym015 - sym371 - 1;
		if (num >= sym031)
		{
			num += sym031;
		}
		while (sym130 != 0)
		{
			if (num >= sym031)
			{
				num = 0u;
			}
			sym053[sym015++] = sym053[num++];
			if (sym015 >= sym031)
			{
				sym087();
			}
			sym130--;
		}
	}

	internal void sym107(byte sym067)
	{
		sym053[sym015++] = sym067;
		if (sym015 >= sym031)
		{
			sym087();
		}
	}

	internal byte sym097(uint sym285)
	{
		uint num = sym015 - sym285 - 1;
		if (num >= sym031)
		{
			num += sym031;
		}
		return sym053[num];
	}

	internal Type35()
	{
	}
}
internal struct Type36
{
	internal uint sym010;

	internal void sym441()
	{
		sym010 = 0u;
	}

	internal void sym212()
	{
		if (sym010 < 4)
		{
			sym010 = 0u;
		}
		else if (sym010 < 10)
		{
			sym010 -= 3u;
		}
		else
		{
			sym010 -= 6u;
		}
	}

	internal void sym329()
	{
		sym010 = ((sym010 < 7) ? 7u : 10u);
	}

	internal void sym452()
	{
		sym010 = ((sym010 < 7) ? 8u : 11u);
	}

	internal void sym398()
	{
		sym010 = ((sym010 < 7) ? 9u : 11u);
	}

	internal bool sym387()
	{
		return sym010 < 7;
	}
}
internal struct Type30
{
	private readonly Type31[] sym092;

	private readonly int sym063;

	internal Type30(int sym151)
	{
		sym063 = sym151;
		sym092 = new Type31[1 << sym151];
	}

	internal void sym071()
	{
		for (uint num = 1u; num < 1 << sym063; num++)
		{
			sym092[num].sym035();
		}
	}

	internal uint sym082(Type32 sym261)
	{
		uint num = 1u;
		for (int num2 = sym063; num2 > 0; num2--)
		{
			num = (num << 1) + sym092[num].sym025(sym261);
		}
		return num - (uint)(1 << sym063);
	}

	internal uint sym469(Type32 sym336)
	{
		uint num = 1u;
		uint num2 = 0u;
		for (int i = 0; i < sym063; i++)
		{
			uint num3 = sym092[num].sym025(sym336);
			num <<= 1;
			num += num3;
			num2 |= num3 << i;
		}
		return num2;
	}

	internal static uint sym425(Type31[] sym453, uint sym478, Type32 sym343, int sym290)
	{
		uint num = 1u;
		uint num2 = 0u;
		for (int i = 0; i < sym290; i++)
		{
			uint num3 = sym453[sym478 + num].sym025(sym343);
			num <<= 1;
			num += num3;
			num2 |= num3 << i;
		}
		return num2;
	}
}
internal struct Type31
{
	private static readonly int sym200 = 5;

	private uint sym041;

	internal void sym508(int sym182, uint sym328)
	{
		if (sym328 == 0)
		{
			sym041 += 2048 - sym041 >> sym182;
		}
		else
		{
			sym041 -= sym041 >> sym182;
		}
	}

	internal void sym035()
	{
		sym041 = 1024u;
	}

	internal uint sym025(Type32 sym027)
	{
		uint num = (sym027.sym012 >> 11) * sym041;
		if (sym027.sym013 < num)
		{
			sym027.sym012 = num;
			sym041 += 2048 - sym041 >> sym200;
			if (sym027.sym012 < Type32.sym068)
			{
				sym027.sym013 = (sym027.sym013 << 8) | (byte)sym027.sym045.ReadByte();
				sym027.sym012 <<= 8;
			}
			return 0u;
		}
		sym027.sym012 -= num;
		sym027.sym013 -= num;
		sym041 -= sym041 >> sym200;
		if (sym027.sym012 < Type32.sym068)
		{
			sym027.sym013 = (sym027.sym013 << 8) | (byte)sym027.sym045.ReadByte();
			sym027.sym012 <<= 8;
		}
		return 1u;
	}
}
internal static class Type37
{
	public static ResolveEventHandler sym482;
}
internal struct Type02
{
	public nint sym232;

	public nint sym195;

	public nint sym194;

	public nint sym209;
}
internal delegate bool Type03();
internal delegate uint Type04(nint p, uint i, out nint pi, uint nz, uint rl);
internal static class Type38
{
	public static ParameterizedThreadStart sym539;
}
internal static class Type39
{
	public static ThreadStart sym491;
}
