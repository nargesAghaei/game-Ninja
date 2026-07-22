using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace game
{
    static class Parameters
    {
        public static string SelectedTir { get; set; } = ImageAddress.Tir[1];
        public static List<string> SelectedNinja { get; set; } = ImageAddress.ninja1;
        public static bool IsHome { get; set; } = false;
        public static byte Almas { get; set; } = 0;
        public static List<string> SelectedNinjaReverse { get; set; } = ImageAddress.ninja1Reverse;
        public static bool Win { get; set; } = false;
        public static int NextLevel { get; set; } = 0;
    }
}
