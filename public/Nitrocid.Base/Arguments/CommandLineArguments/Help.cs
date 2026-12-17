//
// Nitrocid  Copyright (C) 2018-2026  Aptivi
//
// This file is part of Nitrocid
//
// Nitrocid is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
//
// Nitrocid is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY, without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
//
// You should have received a copy of the GNU General Public License
// along with this program.  If not, see <https://www.gnu.org/licenses/>.
//

using Terminaux.Themes.Colors;
using Terminaux.Shell.Arguments.Base;
using Terminaux.Shell.Arguments.Base.Help;
using Terminaux.Writer.ConsoleWriters;
using Nitrocid.Base.Languages;
using Nitrocid.Base.Kernel.Power;
using System.Collections.Generic;

namespace Nitrocid.Base.Arguments.CommandLineArguments
{
    class HelpArgument : BaseArgument, IArgument
    {
        public override string Argument =>
            "help";

        public override string HelpDefinition =>
            LanguageTools.GetLocalized("NKS_SHELL_SHELLS_COMMAND_HELP_DESC");

        public override void Execute(ArgumentParameters parameters)
        {
            List<BaseArgument> arguments = [.. KernelArguments.AvailableCMDLineArgs];
            foreach (var argument in KernelArguments.OutArgs)
                arguments.Add(argument);
            TextWriterColor.Write(LanguageTools.GetLocalized("NKS_ARGUMENTS_HELP_LISTING"), true, ThemeColorType.ListTitle);
            ArgumentHelpPrint.ShowArgsHelp([.. arguments]);
            PowerManager.hardShutdown = true;
            PowerManager.KernelShutdown = true;
        }
    }
}
