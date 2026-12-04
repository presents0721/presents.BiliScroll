using System;
using System.Diagnostics;
using System.Reflection;
using System.Threading.Tasks;

/// <summary>
/// 跨端兼容：新框架（手机 5.6+）有 Alife.Foundation.AlifeRuntime，
/// PC 老框架（5.2.1）没有。反射调用，老框架上回退到 Process.Start，
/// 避免因引用不存在的类导致整个插件编译失败。
/// 该文件会被复制进每个需要打开网页的插件目录（热编译插件各自独立编译）。
/// </summary>
internal static class AlifeRuntimeCompat
{
    public static Task OpenUrlAsync(string urlOrPath)
    {
        try
        {
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type? t = asm.GetType("Alife.Foundation.AlifeRuntime");
                var m = t?.GetMethod("OpenUrlAsync", BindingFlags.Public | BindingFlags.Static);
                if (m != null)
                    return m.Invoke(null, new object?[] { urlOrPath }) as Task ?? Task.CompletedTask;
            }
        }
        catch { }
        // 老框架（PC 5.2.1）回退：用系统默认程序打开
        try
        {
            Process.Start(new ProcessStartInfo(urlOrPath) { UseShellExecute = true });
        }
        catch { }
        return Task.CompletedTask;
    }

    public static Task RevealFolderAsync(string path)
    {
        try
        {
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type? t = asm.GetType("Alife.Foundation.AlifeRuntime");
                var m = t?.GetMethod("RevealFolderAsync", BindingFlags.Public | BindingFlags.Static);
                if (m != null)
                    return m.Invoke(null, new object?[] { path }) as Task ?? Task.CompletedTask;
            }
        }
        catch { }
        // 老框架回退：用资源管理器打开文件夹
        try
        {
            Process.Start(new ProcessStartInfo("explorer.exe", "\"" + path + "\"") { UseShellExecute = true });
        }
        catch { }
        return Task.CompletedTask;
    }
}
