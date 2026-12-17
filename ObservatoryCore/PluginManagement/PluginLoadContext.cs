using System;
using System.Collections.Generic;
using System.Runtime.Loader;
using System.Text;

namespace Observatory.PluginManagement
{
    internal class PluginLoadContext : AssemblyLoadContext
    {
        public PluginLoadContext()
            : base("PluginLoadContext", isCollectible: true) { }

        protected override System.Reflection.Assembly? Load(
            System.Reflection.AssemblyName assemblyName
        )
        {
            return null;
        }
    }
}
