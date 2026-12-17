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

using Terminaux.Shell.Arguments.Base;
using System;
using Nitrocid.Base.Kernel.Debugging;
using Nitrocid.Base.Kernel;
using SpecProbe.Software.Platform;
using Nitrocid.Base.Languages;

namespace Nitrocid.Base.Arguments.CommandLineArguments
{
    class DebugArgument : BaseArgument, IArgument
    {
        public override string Argument =>
            "debug";

        public override string HelpDefinition =>
            LanguageTools.GetLocalized("NKS_ARGUMENTS_ARGUMENT_DEBUG_DESC");

        public override void Execute(ArgumentParameters parameters)
        {
            KernelEntry.DebugMode = true;

            // Write headers for debug
            DebugWriter.WriteDebug(DebugLevel.I,
                "Kernel initialized, version {0}.\n" +
                "Kernel mod API version {1}.\n" +
                "OS: {2}",
                vars: [KernelReleaseInfo.VersionFullStr, KernelReleaseInfo.ApiVersion.ToString(), Environment.OSVersion.ToString()]
            );
            if (PlatformHelper.IsOnUnixMusl())
                DebugWriter.WriteDebug(DebugLevel.I, "Running on musl");
        }
    }
}
