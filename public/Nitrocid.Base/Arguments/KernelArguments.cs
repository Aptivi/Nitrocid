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

using Nitrocid.Base.Arguments.CommandLineArguments;
using Nitrocid.Base.Languages;
using System.Collections.Generic;
using Terminaux.Shell.Arguments;
using Terminaux.Shell.Arguments.Base;

namespace Nitrocid.Base.Arguments
{
    internal static class KernelArguments
    {
        internal static BaseArgument[] AvailableCMDLineArgs =>
            [
                new QuietArgument(),
                new MaintenanceArgument(),
                new SafeArgument(),
                new TestInteractiveArgument(),
                new DebugArgument(),
                new TerminalDebugArgument(),
                new ResetArgument(),
                new NoAltBufferArgument(),
                new AttachArgument(),
                new VerbosePrebootArgument(),
                new NoPrebootSplashArgument(),
            ];

        internal static BaseArgument[] OutArgs =>
            [
                new HelpArgument(),
                new VersionArgument(),
                new ApiVersionArgument(),
                new VersionCodeArgument(),
                new ApiVersionCodeArgument(),
                new LangArgument(),
            ];
    }
}
