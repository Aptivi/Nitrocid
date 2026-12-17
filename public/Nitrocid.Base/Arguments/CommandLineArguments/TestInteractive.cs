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

using Nitrocid.Base.Kernel.Debugging.Testing;
using Nitrocid.Base.Kernel.Power;
using Nitrocid.Base.Kernel.Starting;
using Nitrocid.Base.Languages;
using Terminaux.Shell.Arguments.Base;

namespace Nitrocid.Base.Arguments.CommandLineArguments
{
    class TestInteractiveArgument : BaseArgument, IArgument
    {
        public override string Argument =>
            "testInteractive";

        public override string HelpDefinition =>
            LanguageTools.GetLocalized("NKS_ARGUMENTS_ARGUMENT_TESTINTERACTIVE_DESC");

        public override void Execute(ArgumentParameters parameters)
        {
            KernelStageTools.StageTimer.Stop();
            TestInteractive.OpenTestInteractiveCli();
            KernelStageTools.StageTimer.Start();
            PowerManager.KernelShutdown = true;
        }
    }
}
