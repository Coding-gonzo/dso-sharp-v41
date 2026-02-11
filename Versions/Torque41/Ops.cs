/**
 * Ops.cs
 *
 * Copyright (C) 2024 Elletra
 *
 * This file is part of the DSO Sharp source code. It may be used under the BSD 3-Clause License.
 *
 * For full terms, see the LICENSE file or visit https://spdx.org/licenses/BSD-3-Clause.html
 */

namespace DSO.Versions.Torque41
{
	/// <summary>
	/// Torque/Torque2D era opcode layout used by DSO version 41.
	/// </summary>
	public class Ops : Constructor.Ops
	{
		public override uint OP_DOCBLOCK_STR => 0x44;
		public override uint OP_LOADIMMED_IDENT => 0x45;

		public override uint OP_CALLFUNC_RESOLVE => 0x46;
		public override uint OP_CALLFUNC => 0x47;

		public override uint OP_ADVANCE_STR => 0x48;
		public override uint OP_ADVANCE_STR_APPENDCHAR => 0x49;
		public override uint OP_ADVANCE_STR_COMMA => 0x4A;
		public override uint OP_ADVANCE_STR_NUL => 0x4B;
		public override uint OP_REWIND_STR => 0x4C;
		public override uint OP_TERMINATE_REWIND_STR => 0x4D;
		public override uint OP_COMPARE_STR => 0x4E;

		public override uint OP_PUSH => 0x4F;
		public override uint OP_PUSH_FRAME => 0x50;

		public override uint OP_BREAK => 0x51;

		public override uint OP_UNIT_CONVERSION => OP_INVALID;
		public override uint OP_INVALID => 0x52;
	}
}
