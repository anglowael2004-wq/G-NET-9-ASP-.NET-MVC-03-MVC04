using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gym.bll.Comment
{
    public sealed record Ruselt(bool Success, string? error = null, Ruseltkind kind = Ruseltkind.ok)
    {
        public static Ruselt ok() => new(true);

        public static Ruselt fil(string error, Ruseltkind kind = Ruseltkind.confilct) => new(false, error, kind);
        public static Ruselt notfound(string error = "notfound") => new(false, error, Ruseltkind.notfound);
        public static Ruselt vailtion(string error) => new(false, error, Ruseltkind.vaildationfailed);
    }
    public sealed record Ruselt<t>(bool Success, t? value, string? error = null, Ruseltkind kind = Ruseltkind.ok)
    {
        public static Ruselt<t> ok(t value) => new(true,value);
        public static Ruselt<t> fil(string error, Ruseltkind kind = Ruseltkind.confilct) => new(false, default,error, kind);
        public static Ruselt<t> notfound(string error = "notfound") => new(false, default,error, Ruseltkind.notfound);
    }
}
