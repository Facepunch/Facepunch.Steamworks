using System;

namespace Steamworks.Data
{
	/// <summary>
	/// Describes one branch of an app, from <see cref="SteamApps.Betas"/>.
	/// </summary>
	public struct BetaInfo
	{
		internal BetaBranchFlags Flags;

		/// <summary>
		/// The branch's name, as <see cref="SteamApps.CurrentBetaName"/> and <see cref="SteamApps.SetActiveBeta"/> name it.
		/// </summary>
		public string Name { get; internal set; }

		/// <summary>
		/// The branch's description, as set on Steamworks.
		/// </summary>
		public string Description { get; internal set; }

		/// <summary>
		/// The build the branch is set to now. Compare it with <see cref="SteamApps.BuildId"/>.
		/// </summary>
		public int BuildId { get; internal set; }

		/// <summary>
		/// When the branch was last updated, or <see langword="null"/> if Steam doesn't say.
		/// </summary>
		public DateTime? LastUpdated { get; internal set; }

		/// <summary>
		/// Whether this is the default "public" branch.
		/// </summary>
		public bool IsDefault => ( Flags & BetaBranchFlags.Default ) != 0;

		/// <summary>
		/// Whether the player can select this branch.
		/// </summary>
		public bool IsAvailable => ( Flags & BetaBranchFlags.Available ) != 0;

		/// <summary>
		/// Whether this branch is protected by a password.
		/// </summary>
		public bool IsPrivate => ( Flags & BetaBranchFlags.Private ) != 0;

		/// <summary>
		/// Whether this is the branch the player has selected.
		/// </summary>
		public bool IsSelected => ( Flags & BetaBranchFlags.Selected ) != 0;

		/// <summary>
		/// Whether this is the branch that is installed.
		/// </summary>
		public bool IsInstalled => ( Flags & BetaBranchFlags.Installed ) != 0;
	}
}
