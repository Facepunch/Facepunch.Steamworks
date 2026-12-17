using System.Runtime.InteropServices;

namespace Steamworks.Data
{
	/// <summary>
	/// Describe the status of a connection
	/// </summary>
	[StructLayout( LayoutKind.Sequential, Pack = Platform.StructPlatformPackSize )]
	public struct ConnectionStatus
	{
		internal ConnectionState state; // m_eState ESteamNetworkingConnectionState
		internal int ping; // m_nPing int
		internal float connectionQualityLocal; // m_flConnectionQualityLocal float
		internal float connectionQualityRemote; // m_flConnectionQualityRemote float
		internal float outPacketsPerSec; // m_flOutPacketsPerSec float
		internal float outBytesPerSec; // m_flOutBytesPerSec float
		internal float inPacketsPerSec; // m_flInPacketsPerSec float
		internal float inBytesPerSec; // m_flInBytesPerSec float
		internal int sendRateBytesPerSecond; // m_nSendRateBytesPerSecond int
		internal int cbPendingUnreliable; // m_cbPendingUnreliable int
		internal int cbPendingReliable; // m_cbPendingReliable int
		internal int cbSentUnackedReliable; // m_cbSentUnackedReliable int
		internal long ecQueueTime; // m_usecQueueTime SteamNetworkingMicroseconds
		internal int usecMaxJitter; // m_usecMaxJitter int32
		[MarshalAs( UnmanagedType.ByValArray, SizeConst = 15, ArraySubType = UnmanagedType.U4 )]
		internal uint[] reserved; // reserved uint32 [15]

		/// <summary>
		/// Current ping (ms)
		/// </summary>
		public int Ping => ping;

		/// <summary>
		/// Highest packet jitter (microseconds) since the connection's status was last read, or a negative value if there's no data.
		/// Reading the status resets it, so read it from one place only. Not every connection can measure jitter.
		/// </summary>
		public int MaxJitter => usecMaxJitter;

		/// <summary>
		/// Outgoing packets per second
		/// </summary>
		public float OutPacketsPerSec => outPacketsPerSec;

		/// <summary>
		/// Outgoing bytes per second
		/// </summary>
		public float OutBytesPerSec => outBytesPerSec;

		/// <summary>
		/// Incoming packets per second
		/// </summary>
		public float InPacketsPerSec => inPacketsPerSec;

		/// <summary>
		/// Incoming bytes per second
		/// </summary>
		public float InBytesPerSec => inBytesPerSec;

		/// <summary>
		/// Connection quality measured locally, 0...1 (percentage of packets delivered end-to-end in order).
		/// </summary>
		public float ConnectionQualityLocal => connectionQualityLocal;

		/// <summary>
		/// Packet delivery success rate as observed from remote host, 0...1 (percentage of packets delivered end-to-end in order).
		/// </summary>
		public float ConnectionQualityRemote => connectionQualityRemote;

		/// <summary>
		/// Number of bytes unreliable data pending to be sent. This is data that you have recently requested to be sent but has not yet actually been put on the wire.
		/// </summary>
		public int PendingUnreliable => cbPendingUnreliable;

		/// <summary>
		/// Number of bytes reliable data pending to be sent. This is data that you have recently requested to be sent but has not yet actually been put on the wire.
		/// </summary>
		public int PendingReliable => cbPendingReliable;

		/// <summary>
		/// Number of bytes of reliable data that has been placed the wire, but for which we have not yet received an acknowledgment, and thus we may have to re-transmit.
		/// </summary>
		public int SentUnackedReliable => cbSentUnackedReliable;
	}
}