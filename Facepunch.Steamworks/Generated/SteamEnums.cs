using System;
using System.Runtime.InteropServices;
using System.Linq;
using Steamworks.Data;
using System.Threading.Tasks;

namespace Steamworks
{
	//
	// ESteamIPType
	//
	internal enum SteamIPType : int
	{
		Type4 = 0,
		Type6 = 1,
	}
	
	//
	// EUniverse
	//
	public enum Universe : int
	{
		Invalid = 0,
		Public = 1,
		Beta = 2,
		Internal = 3,
		Dev = 4,
		Max = 5,
	}
	
	//
	// EResult
	//
	public enum Result : int
	{
		None = 0,
		OK = 1,
		Fail = 2,
		NoConnection = 3,
		InvalidPassword = 5,
		LoggedInElsewhere = 6,
		InvalidProtocolVer = 7,
		InvalidParam = 8,
		FileNotFound = 9,
		Busy = 10,
		InvalidState = 11,
		InvalidName = 12,
		InvalidEmail = 13,
		DuplicateName = 14,
		AccessDenied = 15,
		Timeout = 16,
		Banned = 17,
		AccountNotFound = 18,
		InvalidSteamID = 19,
		ServiceUnavailable = 20,
		NotLoggedOn = 21,
		Pending = 22,
		EncryptionFailure = 23,
		InsufficientPrivilege = 24,
		LimitExceeded = 25,
		Revoked = 26,
		Expired = 27,
		AlreadyRedeemed = 28,
		DuplicateRequest = 29,
		AlreadyOwned = 30,
		IPNotFound = 31,
		PersistFailed = 32,
		LockingFailed = 33,
		LogonSessionReplaced = 34,
		ConnectFailed = 35,
		HandshakeFailed = 36,
		IOFailure = 37,
		RemoteDisconnect = 38,
		ShoppingCartNotFound = 39,
		Blocked = 40,
		Ignored = 41,
		NoMatch = 42,
		AccountDisabled = 43,
		ServiceReadOnly = 44,
		AccountNotFeatured = 45,
		AdministratorOK = 46,
		ContentVersion = 47,
		TryAnotherCM = 48,
		PasswordRequiredToKickSession = 49,
		AlreadyLoggedInElsewhere = 50,
		Suspended = 51,
		Cancelled = 52,
		DataCorruption = 53,
		DiskFull = 54,
		RemoteCallFailed = 55,
		PasswordUnset = 56,
		ExternalAccountUnlinked = 57,
		PSNTicketInvalid = 58,
		ExternalAccountAlreadyLinked = 59,
		RemoteFileConflict = 60,
		IllegalPassword = 61,
		SameAsPreviousValue = 62,
		AccountLogonDenied = 63,
		CannotUseOldPassword = 64,
		InvalidLoginAuthCode = 65,
		AccountLogonDeniedNoMail = 66,
		HardwareNotCapableOfIPT = 67,
		IPTInitError = 68,
		ParentalControlRestricted = 69,
		FacebookQueryError = 70,
		ExpiredLoginAuthCode = 71,
		IPLoginRestrictionFailed = 72,
		AccountLockedDown = 73,
		AccountLogonDeniedVerifiedEmailRequired = 74,
		NoMatchingURL = 75,
		BadResponse = 76,
		RequirePasswordReEntry = 77,
		ValueOutOfRange = 78,
		UnexpectedError = 79,
		Disabled = 80,
		InvalidCEGSubmission = 81,
		RestrictedDevice = 82,
		RegionLocked = 83,
		RateLimitExceeded = 84,
		AccountLoginDeniedNeedTwoFactor = 85,
		ItemDeleted = 86,
		AccountLoginDeniedThrottle = 87,
		TwoFactorCodeMismatch = 88,
		TwoFactorActivationCodeMismatch = 89,
		AccountAssociatedToMultiplePartners = 90,
		NotModified = 91,
		NoMobileDevice = 92,
		TimeNotSynced = 93,
		SmsCodeFailed = 94,
		AccountLimitExceeded = 95,
		AccountActivityLimitExceeded = 96,
		PhoneActivityLimitExceeded = 97,
		RefundToWallet = 98,
		EmailSendFailure = 99,
		NotSettled = 100,
		NeedCaptcha = 101,
		GSLTDenied = 102,
		GSOwnerDenied = 103,
		InvalidItemType = 104,
		IPBanned = 105,
		GSLTExpired = 106,
		InsufficientFunds = 107,
		TooManyPending = 108,
		NoSiteLicensesFound = 109,
		WGNetworkSendExceeded = 110,
		AccountNotFriends = 111,
		LimitedUserAccount = 112,
		CantRemoveItem = 113,
		AccountDeleted = 114,
		ExistingUserCancelledLicense = 115,
		CommunityCooldown = 116,
		NoLauncherSpecified = 117,
		MustAgreeToSSA = 118,
		LauncherMigrated = 119,
		SteamRealmMismatch = 120,
		InvalidSignature = 121,
		ParseFailure = 122,
		NoVerifiedPhone = 123,
		InsufficientBattery = 124,
		ChargerRequired = 125,
		CachedCredentialInvalid = 126,
		K_EResultPhoneNumberIsVOIP = 127,
		NotSupported = 128,
		FamilySizeLimitExceeded = 129,
		OfflineAppCacheInvalid = 130,
		TryLater = 131,
	}
	
	//
	// EVoiceResult
	//
	internal enum VoiceResult : int
	{
		OK = 0,
		NotInitialized = 1,
		NotRecording = 2,
		NoData = 3,
		BufferTooSmall = 4,
		DataCorrupted = 5,
		Restricted = 6,
		UnsupportedCodec = 7,
		ReceiverOutOfDate = 8,
		ReceiverDidNotAnswer = 9,
	}
	
	//
	// EDenyReason
	//
	internal enum DenyReason : int
	{
		Invalid = 0,
		InvalidVersion = 1,
		Generic = 2,
		NotLoggedOn = 3,
		NoLicense = 4,
		Cheater = 5,
		LoggedInElseWhere = 6,
		UnknownText = 7,
		IncompatibleAnticheat = 8,
		MemoryCorruption = 9,
		IncompatibleSoftware = 10,
		SteamConnectionLost = 11,
		SteamConnectionError = 12,
		SteamResponseTimedOut = 13,
		SteamValidationStalled = 14,
		SteamOwnerLeftGuestUser = 15,
	}
	
	//
	// EBeginAuthSessionResult
	//
	public enum BeginAuthResult : int
	{
		OK = 0,
		InvalidTicket = 1,
		DuplicateRequest = 2,
		InvalidVersion = 3,
		GameMismatch = 4,
		ExpiredTicket = 5,
	}
	
	//
	// EAuthSessionResponse
	//
	public enum AuthResponse : int
	{
		OK = 0,
		UserNotConnectedToSteam = 1,
		NoLicenseOrExpired = 2,
		VACBanned = 3,
		LoggedInElseWhere = 4,
		VACCheckTimedOut = 5,
		AuthTicketCanceled = 6,
		AuthTicketInvalidAlreadyUsed = 7,
		AuthTicketInvalid = 8,
		PublisherIssuedBan = 9,
		AuthTicketNetworkIdentityFailure = 10,
	}
	
	//
	// EUserHasLicenseForAppResult
	//
	public enum UserHasLicenseForAppResult : int
	{
		HasLicense = 0,
		DoesNotHaveLicense = 1,
		NoAuth = 2,
	}
	
	//
	// EAccountType
	//
	internal enum AccountType : int
	{
		Invalid = 0,
		Individual = 1,
		Multiseat = 2,
		GameServer = 3,
		AnonGameServer = 4,
		Pending = 5,
		ContentServer = 6,
		Clan = 7,
		Chat = 8,
		ConsoleUser = 9,
		AnonUser = 10,
		Max = 11,
	}
	
	//
	// EChatEntryType
	//
	internal enum ChatEntryType : int
	{
		Invalid = 0,
		ChatMsg = 1,
		Typing = 2,
		InviteGame = 3,
		Emote = 4,
		LeftConversation = 6,
		Entered = 7,
		WasKicked = 8,
		WasBanned = 9,
		Disconnected = 10,
		HistoricalChat = 11,
		LinkBlocked = 14,
	}
	
	//
	// EChatRoomEnterResponse
	//
	public enum RoomEnter : int
	{
		Success = 1,
		DoesntExist = 2,
		NotAllowed = 3,
		Full = 4,
		Error = 5,
		Banned = 6,
		Limited = 7,
		ClanDisabled = 8,
		CommunityBan = 9,
		MemberBlockedYou = 10,
		YouBlockedMember = 11,
		RatelimitExceeded = 15,
	}
	
	//
	// EChatSteamIDInstanceFlags
	//
	internal enum ChatSteamIDInstanceFlags : int
	{
		AccountInstanceMask = 4095,
		InstanceFlagClan = 524288,
		InstanceFlagLobby = 262144,
		InstanceFlagMMSLobby = 131072,
	}
	
	//
	// ENotificationPosition
	//
	public enum NotificationPosition : int
	{
		Invalid = -1,
		TopLeft = 0,
		TopRight = 1,
		BottomLeft = 2,
		BottomRight = 3,
	}
	
	//
	// EBroadcastUploadResult
	//
	public enum BroadcastUploadResult : int
	{
		None = 0,
		OK = 1,
		InitFailed = 2,
		FrameFailed = 3,
		Timeout = 4,
		BandwidthExceeded = 5,
		LowFPS = 6,
		MissingKeyFrames = 7,
		NoConnection = 8,
		RelayFailed = 9,
		SettingsChanged = 10,
		MissingAudio = 11,
		TooFarBehind = 12,
		TranscodeBehind = 13,
		NotAllowedToPlay = 14,
		Busy = 15,
		Banned = 16,
		AlreadyActive = 17,
		ForcedOff = 18,
		AudioBehind = 19,
		Shutdown = 20,
		Disconnect = 21,
		VideoInitFailed = 22,
		AudioInitFailed = 23,
	}
	
	//
	// EMarketNotAllowedReasonFlags
	//
	internal enum MarketNotAllowedReasonFlags : int
	{
		None = 0,
		TemporaryFailure = 1,
		AccountDisabled = 2,
		AccountLockedDown = 4,
		AccountLimited = 8,
		TradeBanned = 16,
		AccountNotTrusted = 32,
		SteamGuardNotEnabled = 64,
		SteamGuardOnlyRecentlyEnabled = 128,
		RecentPasswordReset = 256,
		NewPaymentMethod = 512,
		InvalidCookie = 1024,
		UsingNewDevice = 2048,
		RecentSelfRefund = 4096,
		NewPaymentMethodCannotBeVerified = 8192,
		NoRecentPurchases = 16384,
		AcceptedWalletGift = 32768,
		TradeCooldown = 65536,
	}
	
	//
	// EDurationControlProgress
	//
	public enum DurationControlProgress : int
	{
		Progress_Full = 0,
		Progress_Half = 1,
		Progress_None = 2,
		ExitSoon_3h = 3,
		ExitSoon_5h = 4,
		ExitSoon_Night = 5,
	}
	
	//
	// EDurationControlNotification
	//
	internal enum DurationControlNotification : int
	{
		None = 0,
		DurationControlNotification1Hour = 1,
		DurationControlNotification3Hours = 2,
		HalfProgress = 3,
		NoProgress = 4,
		ExitSoon_3h = 5,
		ExitSoon_5h = 6,
		ExitSoon_Night = 7,
	}
	
	//
	// EDurationControlOnlineState
	//
	internal enum DurationControlOnlineState : int
	{
		Invalid = 0,
		Offline = 1,
		Online = 2,
		OnlineHighPri = 3,
	}
	
	//
	// EBetaBranchFlags
	//
	internal enum BetaBranchFlags : int
	{
		None = 0,
		Default = 1,
		Available = 2,
		Private = 4,
		Selected = 8,
		Installed = 16,
	}
	
	//
	// ESteamIPv6ConnectivityProtocol
	//
	internal enum SteamIPv6ConnectivityProtocol : int
	{
		Invalid = 0,
		HTTP = 1,
		UDP = 2,
	}
	
	//
	// ESteamIPv6ConnectivityState
	//
	internal enum SteamIPv6ConnectivityState : int
	{
		Unknown = 0,
		Good = 1,
		Bad = 2,
	}
	
	//
	// EFriendRelationship
	//
	public enum Relationship : int
	{
		None = 0,
		Blocked = 1,
		RequestRecipient = 2,
		Friend = 3,
		RequestInitiator = 4,
		Ignored = 5,
		IgnoredFriend = 6,
		Suggested_DEPRECATED = 7,
		Max = 8,
	}
	
	//
	// EPersonaState
	//
	public enum FriendState : int
	{
		Offline = 0,
		Online = 1,
		Busy = 2,
		Away = 3,
		Snooze = 4,
		LookingToTrade = 5,
		LookingToPlay = 6,
		Invisible = 7,
		Max = 8,
	}
	
	//
	// EFriendFlags
	//
	internal enum FriendFlags : int
	{
		None = 0,
		Blocked = 1,
		FriendshipRequested = 2,
		Immediate = 4,
		ClanMember = 8,
		OnGameServer = 16,
		RequestingFriendship = 128,
		RequestingInfo = 256,
		Ignored = 512,
		IgnoredFriend = 1024,
		ChatMember = 4096,
		All = 65535,
	}
	
	//
	// EOverlayToStoreFlag
	//
	public enum OverlayToStoreFlag : int
	{
		None = 0,
		AddToCart = 1,
		AddToCartAndShow = 2,
	}
	
	//
	// EActivateGameOverlayToWebPageMode
	//
	internal enum ActivateGameOverlayToWebPageMode : int
	{
		Default = 0,
		Modal = 1,
	}
	
	//
	// ECommunityProfileItemType
	//
	internal enum CommunityProfileItemType : int
	{
		AnimatedAvatar = 0,
		AvatarFrame = 1,
		ProfileModifier = 2,
		ProfileBackground = 3,
		MiniProfileBackground = 4,
	}
	
	//
	// ECommunityProfileItemProperty
	//
	internal enum CommunityProfileItemProperty : int
	{
		ImageSmall = 0,
		ImageLarge = 1,
		InternalName = 2,
		Title = 3,
		Description = 4,
		AppID = 5,
		TypeID = 6,
		Class = 7,
		MovieWebM = 8,
		MovieMP4 = 9,
		MovieWebMSmall = 10,
		MovieMP4Small = 11,
	}
	
	//
	// EPersonaChange
	//
	internal enum PersonaChange : int
	{
		Name = 1,
		Status = 2,
		ComeOnline = 4,
		GoneOffline = 8,
		GamePlayed = 16,
		GameServer = 32,
		Avatar = 64,
		JoinedSource = 128,
		LeftSource = 256,
		RelationshipChanged = 512,
		NameFirstSet = 1024,
		Broadcast = 2048,
		Nickname = 4096,
		SteamLevel = 8192,
		RichPresence = 16384,
	}
	
	//
	// ESteamAPICallFailure
	//
	internal enum SteamAPICallFailure : int
	{
		None = -1,
		SteamGone = 0,
		NetworkFailure = 1,
		InvalidHandle = 2,
		MismatchedCallback = 3,
	}
	
	//
	// EGamepadTextInputMode
	//
	public enum GamepadTextInputMode : int
	{
		Normal = 0,
		Password = 1,
	}
	
	//
	// EGamepadTextInputLineMode
	//
	public enum GamepadTextInputLineMode : int
	{
		SingleLine = 0,
		MultipleLines = 1,
	}
	
	//
	// EFloatingGamepadTextInputMode
	//
	public enum TextInputMode : int
	{
		SingleLine = 0,
		MultipleLines = 1,
		Email = 2,
		Numeric = 3,
	}
	
	//
	// ETextFilteringContext
	//
	public enum TextFilteringContext : int
	{
		Unknown = 0,
		GameContent = 1,
		Chat = 2,
		Name = 3,
	}
	
	//
	// ESteamHardwareType
	//
	public enum SteamHardwareType : int
	{
		None = 0,
		SteamDeck = 1,
		SteamMachine = 2,
		SteamFrame = 3,
	}
	
	//
	// ESteamHardwareDefaultConfig
	//
	internal enum SteamHardwareDefaultConfig : int
	{
		None = 0,
		Low = 1,
		Medium = 2,
		High = 3,
		Max = 4,
		SteamDeck = 5,
		SteamMachine = 6,
		SteamFrame = 7,
	}
	
	//
	// ECheckFileSignature
	//
	public enum CheckFileSignature : int
	{
		InvalidSignature = 0,
		ValidSignature = 1,
		FileNotFound = 2,
		NoSignaturesFoundForThisApp = 3,
		NoSignaturesFoundForThisFile = 4,
	}
	
	//
	// EMatchMakingServerResponse
	//
	internal enum MatchMakingServerResponse : int
	{
		ServerResponded = 0,
		ServerFailedToRespond = 1,
		NoServersListedOnMasterServer = 2,
	}
	
	//
	// ELobbyType
	//
	internal enum LobbyType : int
	{
		Private = 0,
		FriendsOnly = 1,
		Public = 2,
		Invisible = 3,
		PrivateUnique = 4,
	}
	
	//
	// ELobbyComparison
	//
	internal enum LobbyComparison : int
	{
		EqualToOrLessThan = -2,
		LessThan = -1,
		Equal = 0,
		GreaterThan = 1,
		EqualToOrGreaterThan = 2,
		NotEqual = 3,
	}
	
	//
	// ELobbyDistanceFilter
	//
	internal enum LobbyDistanceFilter : int
	{
		Close = 0,
		Default = 1,
		Far = 2,
		Worldwide = 3,
	}
	
	//
	// EChatMemberStateChange
	//
	internal enum ChatMemberStateChange : int
	{
		Entered = 1,
		Left = 2,
		Disconnected = 4,
		Kicked = 8,
		Banned = 16,
	}
	
	//
	// ESteamPartyBeaconLocationType
	//
	internal enum SteamPartyBeaconLocationType : int
	{
		Invalid = 0,
		ChatGroup = 1,
		Max = 2,
	}
	
	//
	// ESteamPartyBeaconLocationData
	//
	internal enum SteamPartyBeaconLocationData : int
	{
		Invalid = 0,
		Name = 1,
		IconURLSmall = 2,
		IconURLMedium = 3,
		IconURLLarge = 4,
	}
	
	//
	// ERemoteStoragePlatform
	//
	internal enum RemoteStoragePlatform : int
	{
		None = 0,
		Windows = 1,
		OSX = 2,
		PS3 = 4,
		Linux = 8,
		Switch = 16,
		Android = 32,
		IOS = 64,
		All = -1,
	}
	
	//
	// ERemoteStoragePublishedFileVisibility
	//
	internal enum RemoteStoragePublishedFileVisibility : int
	{
		Public = 0,
		FriendsOnly = 1,
		Private = 2,
		Unlisted = 3,
	}
	
	//
	// EWorkshopFileType
	//
	internal enum WorkshopFileType : int
	{
		First = 0,
		Community = 0,
		Microtransaction = 1,
		Collection = 2,
		Art = 3,
		Video = 4,
		Screenshot = 5,
		Game = 6,
		Software = 7,
		Concept = 8,
		WebGuide = 9,
		IntegratedGuide = 10,
		Merch = 11,
		ControllerBinding = 12,
		SteamworksAccessInvite = 13,
		SteamVideo = 14,
		GameManagedItem = 15,
		Clip = 16,
		Max = 17,
	}
	
	//
	// EWorkshopVote
	//
	internal enum WorkshopVote : int
	{
		Unvoted = 0,
		For = 1,
		Against = 2,
		Later = 3,
	}
	
	//
	// EWorkshopFileAction
	//
	internal enum WorkshopFileAction : int
	{
		Played = 0,
		Completed = 1,
	}
	
	//
	// EWorkshopEnumerationType
	//
	internal enum WorkshopEnumerationType : int
	{
		RankedByVote = 0,
		Recent = 1,
		Trending = 2,
		FavoritesOfFriends = 3,
		VotedByFriends = 4,
		ContentByFriends = 5,
		RecentFromFollowedUsers = 6,
	}
	
	//
	// EWorkshopVideoProvider
	//
	internal enum WorkshopVideoProvider : int
	{
		None = 0,
		Youtube = 1,
	}
	
	//
	// EUGCReadAction
	//
	internal enum UGCReadAction : int
	{
		ontinueReadingUntilFinished = 0,
		ontinueReading = 1,
		lose = 2,
	}
	
	//
	// ERemoteStorageLocalFileChange
	//
	internal enum RemoteStorageLocalFileChange : int
	{
		Invalid = 0,
		FileUpdated = 1,
		FileDeleted = 2,
	}
	
	//
	// ERemoteStorageFilePathType
	//
	internal enum RemoteStorageFilePathType : int
	{
		Invalid = 0,
		Absolute = 1,
		APIFilename = 2,
	}
	
	//
	// ELeaderboardDataRequest
	//
	internal enum LeaderboardDataRequest : int
	{
		Global = 0,
		GlobalAroundUser = 1,
		Friends = 2,
		Users = 3,
	}
	
	//
	// ELeaderboardSortMethod
	//
	//
	// ELeaderboardDisplayType
	//
	//
	// ELeaderboardUploadScoreMethod
	//
	internal enum LeaderboardUploadScoreMethod : int
	{
		None = 0,
		KeepBest = 1,
		ForceUpdate = 2,
	}
	
	//
	// EGamePerformanceSetting
	//
	public enum GamePerformanceSetting : int
	{
		NotSet = 0,
		Low = 1,
		Medium = 2,
		High = 3,
		Ultra = 4,
		Custom = 5,
	}
	
	//
	// EP2PSessionError
	//
	public enum P2PSessionError : int
	{
		None = 0,
		NoRightsToApp = 2,
		Timeout = 4,
		NotRunningApp_DELETED = 1,
		DestinationNotLoggedIn_DELETED = 3,
		Max = 5,
	}
	
	//
	// EP2PSend
	//
	public enum P2PSend : int
	{
		Unreliable = 0,
		UnreliableNoDelay = 1,
		Reliable = 2,
		ReliableWithBuffering = 3,
	}
	
	//
	// ESNetSocketState
	//
	//
	// ESNetSocketConnectionType
	//
	//
	// EVRScreenshotType
	//
	internal enum VRScreenshotType : int
	{
		None = 0,
		Mono = 1,
		Stereo = 2,
		MonoCubemap = 3,
		MonoPanorama = 4,
		StereoPanorama = 5,
	}
	
	//
	// AudioPlayback_Status
	//
	public enum MusicStatus : int
	{
		Undefined = 0,
		Playing = 1,
		Paused = 2,
		Idle = 3,
	}
	
	//
	// EHTTPMethod
	//
	internal enum HTTPMethod : int
	{
		Invalid = 0,
		GET = 1,
		HEAD = 2,
		POST = 3,
		PUT = 4,
		DELETE = 5,
		OPTIONS = 6,
		PATCH = 7,
	}
	
	//
	// EHTTPStatusCode
	//
	internal enum HTTPStatusCode : int
	{
		Invalid = 0,
		Code100Continue = 100,
		Code101SwitchingProtocols = 101,
		Code200OK = 200,
		Code201Created = 201,
		Code202Accepted = 202,
		Code203NonAuthoritative = 203,
		Code204NoContent = 204,
		Code205ResetContent = 205,
		Code206PartialContent = 206,
		Code300MultipleChoices = 300,
		Code301MovedPermanently = 301,
		Code302Found = 302,
		Code303SeeOther = 303,
		Code304NotModified = 304,
		Code305UseProxy = 305,
		Code307TemporaryRedirect = 307,
		Code308PermanentRedirect = 308,
		Code400BadRequest = 400,
		Code401Unauthorized = 401,
		Code402PaymentRequired = 402,
		Code403Forbidden = 403,
		Code404NotFound = 404,
		Code405MethodNotAllowed = 405,
		Code406NotAcceptable = 406,
		Code407ProxyAuthRequired = 407,
		Code408RequestTimeout = 408,
		Code409Conflict = 409,
		Code410Gone = 410,
		Code411LengthRequired = 411,
		Code412PreconditionFailed = 412,
		Code413RequestEntityTooLarge = 413,
		Code414RequestURITooLong = 414,
		Code415UnsupportedMediaType = 415,
		Code416RequestedRangeNotSatisfiable = 416,
		Code417ExpectationFailed = 417,
		Code4xxUnknown = 418,
		Code421MisdirectedRequest = 421,
		Code422UnprocessableContent = 422,
		Code423Locked = 423,
		Code424FailedDependency = 424,
		Code425TooEarly = 425,
		Code426UpgradeRequired = 426,
		Code428PreconditionRequired = 428,
		Code429TooManyRequests = 429,
		Code431RequestHeaderFieldsTooLarge = 431,
		Code444ConnectionClosed = 444,
		Code451UnavailableForLegalReasons = 451,
		Code500InternalServerError = 500,
		Code501NotImplemented = 501,
		Code502BadGateway = 502,
		Code503ServiceUnavailable = 503,
		Code504GatewayTimeout = 504,
		Code505HTTPVersionNotSupported = 505,
		Code506VariantAlsoNegotiates = 506,
		Code507InsufficientStorage = 507,
		Code508LoopDetected = 508,
		Code510NotExtended = 510,
		Code511NetworkAuthenticationRequired = 511,
		Code5xxUnknown = 599,
	}
	
	//
	// EInputSourceMode
	//
	public enum InputSourceMode : int
	{
		None = 0,
		Dpad = 1,
		Buttons = 2,
		FourButtons = 3,
		AbsoluteMouse = 4,
		RelativeMouse = 5,
		JoystickMove = 6,
		JoystickMouse = 7,
		JoystickCamera = 8,
		ScrollWheel = 9,
		Trigger = 10,
		TouchMenu = 11,
		MouseJoystick = 12,
		MouseRegion = 13,
		RadialMenu = 14,
		SingleButton = 15,
		Switches = 16,
	}
	
	//
	// EInputActionOrigin
	//
	internal enum InputActionOrigin : int
	{
		None = 0,
		SteamController_A = 1,
		SteamController_B = 2,
		SteamController_X = 3,
		SteamController_Y = 4,
		SteamController_LeftBumper = 5,
		SteamController_RightBumper = 6,
		SteamController_LeftGrip = 7,
		SteamController_RightGrip = 8,
		SteamController_Start = 9,
		SteamController_Back = 10,
		SteamController_LeftPad_Touch = 11,
		SteamController_LeftPad_Swipe = 12,
		SteamController_LeftPad_Click = 13,
		SteamController_LeftPad_DPadNorth = 14,
		SteamController_LeftPad_DPadSouth = 15,
		SteamController_LeftPad_DPadWest = 16,
		SteamController_LeftPad_DPadEast = 17,
		SteamController_RightPad_Touch = 18,
		SteamController_RightPad_Swipe = 19,
		SteamController_RightPad_Click = 20,
		SteamController_RightPad_DPadNorth = 21,
		SteamController_RightPad_DPadSouth = 22,
		SteamController_RightPad_DPadWest = 23,
		SteamController_RightPad_DPadEast = 24,
		SteamController_LeftTrigger_Pull = 25,
		SteamController_LeftTrigger_Click = 26,
		SteamController_RightTrigger_Pull = 27,
		SteamController_RightTrigger_Click = 28,
		SteamController_LeftStick_Move = 29,
		SteamController_LeftStick_Click = 30,
		SteamController_LeftStick_DPadNorth = 31,
		SteamController_LeftStick_DPadSouth = 32,
		SteamController_LeftStick_DPadWest = 33,
		SteamController_LeftStick_DPadEast = 34,
		SteamController_Gyro_Move = 35,
		SteamController_Gyro_Pitch = 36,
		SteamController_Gyro_Yaw = 37,
		SteamController_Gyro_Roll = 38,
		SteamController_Reserved0 = 39,
		SteamController_Reserved1 = 40,
		SteamController_Reserved2 = 41,
		SteamController_Reserved3 = 42,
		SteamController_Reserved4 = 43,
		SteamController_Reserved5 = 44,
		SteamController_Reserved6 = 45,
		SteamController_Reserved7 = 46,
		SteamController_Reserved8 = 47,
		SteamController_Reserved9 = 48,
		SteamController_Reserved10 = 49,
		PS4_X = 50,
		PS4_Circle = 51,
		PS4_Triangle = 52,
		PS4_Square = 53,
		PS4_LeftBumper = 54,
		PS4_RightBumper = 55,
		PS4_Options = 56,
		PS4_Share = 57,
		PS4_LeftPad_Touch = 58,
		PS4_LeftPad_Swipe = 59,
		PS4_LeftPad_Click = 60,
		PS4_LeftPad_DPadNorth = 61,
		PS4_LeftPad_DPadSouth = 62,
		PS4_LeftPad_DPadWest = 63,
		PS4_LeftPad_DPadEast = 64,
		PS4_RightPad_Touch = 65,
		PS4_RightPad_Swipe = 66,
		PS4_RightPad_Click = 67,
		PS4_RightPad_DPadNorth = 68,
		PS4_RightPad_DPadSouth = 69,
		PS4_RightPad_DPadWest = 70,
		PS4_RightPad_DPadEast = 71,
		PS4_CenterPad_Touch = 72,
		PS4_CenterPad_Swipe = 73,
		PS4_CenterPad_Click = 74,
		PS4_CenterPad_DPadNorth = 75,
		PS4_CenterPad_DPadSouth = 76,
		PS4_CenterPad_DPadWest = 77,
		PS4_CenterPad_DPadEast = 78,
		PS4_LeftTrigger_Pull = 79,
		PS4_LeftTrigger_Click = 80,
		PS4_RightTrigger_Pull = 81,
		PS4_RightTrigger_Click = 82,
		PS4_LeftStick_Move = 83,
		PS4_LeftStick_Click = 84,
		PS4_LeftStick_DPadNorth = 85,
		PS4_LeftStick_DPadSouth = 86,
		PS4_LeftStick_DPadWest = 87,
		PS4_LeftStick_DPadEast = 88,
		PS4_RightStick_Move = 89,
		PS4_RightStick_Click = 90,
		PS4_RightStick_DPadNorth = 91,
		PS4_RightStick_DPadSouth = 92,
		PS4_RightStick_DPadWest = 93,
		PS4_RightStick_DPadEast = 94,
		PS4_DPad_North = 95,
		PS4_DPad_South = 96,
		PS4_DPad_West = 97,
		PS4_DPad_East = 98,
		PS4_Gyro_Move = 99,
		PS4_Gyro_Pitch = 100,
		PS4_Gyro_Yaw = 101,
		PS4_Gyro_Roll = 102,
		PS4_DPad_Move = 103,
		PS4_Reserved1 = 104,
		PS4_Reserved2 = 105,
		PS4_Reserved3 = 106,
		PS4_Reserved4 = 107,
		PS4_Reserved5 = 108,
		PS4_Reserved6 = 109,
		PS4_Reserved7 = 110,
		PS4_Reserved8 = 111,
		PS4_Reserved9 = 112,
		PS4_Reserved10 = 113,
		XBoxOne_A = 114,
		XBoxOne_B = 115,
		XBoxOne_X = 116,
		XBoxOne_Y = 117,
		XBoxOne_LeftBumper = 118,
		XBoxOne_RightBumper = 119,
		XBoxOne_Menu = 120,
		XBoxOne_View = 121,
		XBoxOne_LeftTrigger_Pull = 122,
		XBoxOne_LeftTrigger_Click = 123,
		XBoxOne_RightTrigger_Pull = 124,
		XBoxOne_RightTrigger_Click = 125,
		XBoxOne_LeftStick_Move = 126,
		XBoxOne_LeftStick_Click = 127,
		XBoxOne_LeftStick_DPadNorth = 128,
		XBoxOne_LeftStick_DPadSouth = 129,
		XBoxOne_LeftStick_DPadWest = 130,
		XBoxOne_LeftStick_DPadEast = 131,
		XBoxOne_RightStick_Move = 132,
		XBoxOne_RightStick_Click = 133,
		XBoxOne_RightStick_DPadNorth = 134,
		XBoxOne_RightStick_DPadSouth = 135,
		XBoxOne_RightStick_DPadWest = 136,
		XBoxOne_RightStick_DPadEast = 137,
		XBoxOne_DPad_North = 138,
		XBoxOne_DPad_South = 139,
		XBoxOne_DPad_West = 140,
		XBoxOne_DPad_East = 141,
		XBoxOne_DPad_Move = 142,
		XBoxOne_LeftGrip_Lower = 143,
		XBoxOne_LeftGrip_Upper = 144,
		XBoxOne_RightGrip_Lower = 145,
		XBoxOne_RightGrip_Upper = 146,
		XBoxOne_Share = 147,
		XBoxOne_Reserved6 = 148,
		XBoxOne_Reserved7 = 149,
		XBoxOne_Reserved8 = 150,
		XBoxOne_Reserved9 = 151,
		XBoxOne_Reserved10 = 152,
		XBox360_A = 153,
		XBox360_B = 154,
		XBox360_X = 155,
		XBox360_Y = 156,
		XBox360_LeftBumper = 157,
		XBox360_RightBumper = 158,
		XBox360_Start = 159,
		XBox360_Back = 160,
		XBox360_LeftTrigger_Pull = 161,
		XBox360_LeftTrigger_Click = 162,
		XBox360_RightTrigger_Pull = 163,
		XBox360_RightTrigger_Click = 164,
		XBox360_LeftStick_Move = 165,
		XBox360_LeftStick_Click = 166,
		XBox360_LeftStick_DPadNorth = 167,
		XBox360_LeftStick_DPadSouth = 168,
		XBox360_LeftStick_DPadWest = 169,
		XBox360_LeftStick_DPadEast = 170,
		XBox360_RightStick_Move = 171,
		XBox360_RightStick_Click = 172,
		XBox360_RightStick_DPadNorth = 173,
		XBox360_RightStick_DPadSouth = 174,
		XBox360_RightStick_DPadWest = 175,
		XBox360_RightStick_DPadEast = 176,
		XBox360_DPad_North = 177,
		XBox360_DPad_South = 178,
		XBox360_DPad_West = 179,
		XBox360_DPad_East = 180,
		XBox360_DPad_Move = 181,
		XBox360_Reserved1 = 182,
		XBox360_Reserved2 = 183,
		XBox360_Reserved3 = 184,
		XBox360_Reserved4 = 185,
		XBox360_Reserved5 = 186,
		XBox360_Reserved6 = 187,
		XBox360_Reserved7 = 188,
		XBox360_Reserved8 = 189,
		XBox360_Reserved9 = 190,
		XBox360_Reserved10 = 191,
		Switch_A = 192,
		Switch_B = 193,
		Switch_X = 194,
		Switch_Y = 195,
		Switch_LeftBumper = 196,
		Switch_RightBumper = 197,
		Switch_Plus = 198,
		Switch_Minus = 199,
		Switch_Capture = 200,
		Switch_LeftTrigger_Pull = 201,
		Switch_LeftTrigger_Click = 202,
		Switch_RightTrigger_Pull = 203,
		Switch_RightTrigger_Click = 204,
		Switch_LeftStick_Move = 205,
		Switch_LeftStick_Click = 206,
		Switch_LeftStick_DPadNorth = 207,
		Switch_LeftStick_DPadSouth = 208,
		Switch_LeftStick_DPadWest = 209,
		Switch_LeftStick_DPadEast = 210,
		Switch_RightStick_Move = 211,
		Switch_RightStick_Click = 212,
		Switch_RightStick_DPadNorth = 213,
		Switch_RightStick_DPadSouth = 214,
		Switch_RightStick_DPadWest = 215,
		Switch_RightStick_DPadEast = 216,
		Switch_DPad_North = 217,
		Switch_DPad_South = 218,
		Switch_DPad_West = 219,
		Switch_DPad_East = 220,
		Switch_ProGyro_Move = 221,
		Switch_ProGyro_Pitch = 222,
		Switch_ProGyro_Yaw = 223,
		Switch_ProGyro_Roll = 224,
		Switch_DPad_Move = 225,
		Switch_Reserved1 = 226,
		Switch_Reserved2 = 227,
		Switch_Reserved3 = 228,
		Switch_Reserved4 = 229,
		Switch_Reserved5 = 230,
		Switch_Reserved6 = 231,
		Switch_Reserved7 = 232,
		Switch_Reserved8 = 233,
		Switch_Reserved9 = 234,
		Switch_Reserved10 = 235,
		Switch_RightGyro_Move = 236,
		Switch_RightGyro_Pitch = 237,
		Switch_RightGyro_Yaw = 238,
		Switch_RightGyro_Roll = 239,
		Switch_LeftGyro_Move = 240,
		Switch_LeftGyro_Pitch = 241,
		Switch_LeftGyro_Yaw = 242,
		Switch_LeftGyro_Roll = 243,
		Switch_LeftGrip_Lower = 244,
		Switch_LeftGrip_Upper = 245,
		Switch_RightGrip_Lower = 246,
		Switch_RightGrip_Upper = 247,
		Switch_JoyConButton_N = 248,
		Switch_JoyConButton_E = 249,
		Switch_JoyConButton_S = 250,
		Switch_JoyConButton_W = 251,
		Switch_Reserved15 = 252,
		Switch_Reserved16 = 253,
		Switch_Reserved17 = 254,
		Switch_Reserved18 = 255,
		Switch_Reserved19 = 256,
		Switch_Reserved20 = 257,
		PS5_X = 258,
		PS5_Circle = 259,
		PS5_Triangle = 260,
		PS5_Square = 261,
		PS5_LeftBumper = 262,
		PS5_RightBumper = 263,
		PS5_Option = 264,
		PS5_Create = 265,
		PS5_Mute = 266,
		PS5_LeftPad_Touch = 267,
		PS5_LeftPad_Swipe = 268,
		PS5_LeftPad_Click = 269,
		PS5_LeftPad_DPadNorth = 270,
		PS5_LeftPad_DPadSouth = 271,
		PS5_LeftPad_DPadWest = 272,
		PS5_LeftPad_DPadEast = 273,
		PS5_RightPad_Touch = 274,
		PS5_RightPad_Swipe = 275,
		PS5_RightPad_Click = 276,
		PS5_RightPad_DPadNorth = 277,
		PS5_RightPad_DPadSouth = 278,
		PS5_RightPad_DPadWest = 279,
		PS5_RightPad_DPadEast = 280,
		PS5_CenterPad_Touch = 281,
		PS5_CenterPad_Swipe = 282,
		PS5_CenterPad_Click = 283,
		PS5_CenterPad_DPadNorth = 284,
		PS5_CenterPad_DPadSouth = 285,
		PS5_CenterPad_DPadWest = 286,
		PS5_CenterPad_DPadEast = 287,
		PS5_LeftTrigger_Pull = 288,
		PS5_LeftTrigger_Click = 289,
		PS5_RightTrigger_Pull = 290,
		PS5_RightTrigger_Click = 291,
		PS5_LeftStick_Move = 292,
		PS5_LeftStick_Click = 293,
		PS5_LeftStick_DPadNorth = 294,
		PS5_LeftStick_DPadSouth = 295,
		PS5_LeftStick_DPadWest = 296,
		PS5_LeftStick_DPadEast = 297,
		PS5_RightStick_Move = 298,
		PS5_RightStick_Click = 299,
		PS5_RightStick_DPadNorth = 300,
		PS5_RightStick_DPadSouth = 301,
		PS5_RightStick_DPadWest = 302,
		PS5_RightStick_DPadEast = 303,
		PS5_DPad_North = 304,
		PS5_DPad_South = 305,
		PS5_DPad_West = 306,
		PS5_DPad_East = 307,
		PS5_Gyro_Move = 308,
		PS5_Gyro_Pitch = 309,
		PS5_Gyro_Yaw = 310,
		PS5_Gyro_Roll = 311,
		PS5_DPad_Move = 312,
		PS5_LeftGrip = 313,
		PS5_RightGrip = 314,
		PS5_LeftFn = 315,
		PS5_RightFn = 316,
		PS5_Reserved5 = 317,
		PS5_Reserved6 = 318,
		PS5_Reserved7 = 319,
		PS5_Reserved8 = 320,
		PS5_Reserved9 = 321,
		PS5_Reserved10 = 322,
		PS5_Reserved11 = 323,
		PS5_Reserved12 = 324,
		PS5_Reserved13 = 325,
		PS5_Reserved14 = 326,
		PS5_Reserved15 = 327,
		PS5_Reserved16 = 328,
		PS5_Reserved17 = 329,
		PS5_Reserved18 = 330,
		PS5_Reserved19 = 331,
		PS5_Reserved20 = 332,
		SteamDeck_A = 333,
		SteamDeck_B = 334,
		SteamDeck_X = 335,
		SteamDeck_Y = 336,
		SteamDeck_L1 = 337,
		SteamDeck_R1 = 338,
		SteamDeck_Menu = 339,
		SteamDeck_View = 340,
		SteamDeck_LeftPad_Touch = 341,
		SteamDeck_LeftPad_Swipe = 342,
		SteamDeck_LeftPad_Click = 343,
		SteamDeck_LeftPad_DPadNorth = 344,
		SteamDeck_LeftPad_DPadSouth = 345,
		SteamDeck_LeftPad_DPadWest = 346,
		SteamDeck_LeftPad_DPadEast = 347,
		SteamDeck_RightPad_Touch = 348,
		SteamDeck_RightPad_Swipe = 349,
		SteamDeck_RightPad_Click = 350,
		SteamDeck_RightPad_DPadNorth = 351,
		SteamDeck_RightPad_DPadSouth = 352,
		SteamDeck_RightPad_DPadWest = 353,
		SteamDeck_RightPad_DPadEast = 354,
		SteamDeck_L2_SoftPull = 355,
		SteamDeck_L2 = 356,
		SteamDeck_R2_SoftPull = 357,
		SteamDeck_R2 = 358,
		SteamDeck_LeftStick_Move = 359,
		SteamDeck_L3 = 360,
		SteamDeck_LeftStick_DPadNorth = 361,
		SteamDeck_LeftStick_DPadSouth = 362,
		SteamDeck_LeftStick_DPadWest = 363,
		SteamDeck_LeftStick_DPadEast = 364,
		SteamDeck_LeftStick_Touch = 365,
		SteamDeck_RightStick_Move = 366,
		SteamDeck_R3 = 367,
		SteamDeck_RightStick_DPadNorth = 368,
		SteamDeck_RightStick_DPadSouth = 369,
		SteamDeck_RightStick_DPadWest = 370,
		SteamDeck_RightStick_DPadEast = 371,
		SteamDeck_RightStick_Touch = 372,
		SteamDeck_L4 = 373,
		SteamDeck_R4 = 374,
		SteamDeck_L5 = 375,
		SteamDeck_R5 = 376,
		SteamDeck_DPad_Move = 377,
		SteamDeck_DPad_North = 378,
		SteamDeck_DPad_South = 379,
		SteamDeck_DPad_West = 380,
		SteamDeck_DPad_East = 381,
		SteamDeck_Gyro_Move = 382,
		SteamDeck_Gyro_Pitch = 383,
		SteamDeck_Gyro_Yaw = 384,
		SteamDeck_Gyro_Roll = 385,
		SteamDeck_Reserved1 = 386,
		SteamDeck_Reserved2 = 387,
		SteamDeck_Reserved3 = 388,
		SteamDeck_Reserved4 = 389,
		SteamDeck_Reserved5 = 390,
		SteamDeck_Reserved6 = 391,
		SteamDeck_Reserved7 = 392,
		SteamDeck_Reserved8 = 393,
		SteamDeck_Reserved9 = 394,
		SteamDeck_Reserved10 = 395,
		SteamDeck_Reserved11 = 396,
		SteamDeck_Reserved12 = 397,
		SteamDeck_Reserved13 = 398,
		SteamDeck_Reserved14 = 399,
		SteamDeck_Reserved15 = 400,
		SteamDeck_Reserved16 = 401,
		SteamDeck_Reserved17 = 402,
		SteamDeck_Reserved18 = 403,
		SteamDeck_Reserved19 = 404,
		SteamDeck_Reserved20 = 405,
		Horipad_M1 = 406,
		Horipad_M2 = 407,
		Horipad_L4 = 408,
		Horipad_R4 = 409,
		LenovoLegionGo_A = 410,
		LenovoLegionGo_B = 411,
		LenovoLegionGo_X = 412,
		LenovoLegionGo_Y = 413,
		LenovoLegionGo_LB = 414,
		LenovoLegionGo_RB = 415,
		LenovoLegionGo_Menu = 416,
		LenovoLegionGo_View = 417,
		LenovoLegionGo_LeftPad_Touch = 418,
		LenovoLegionGo_LeftPad_Swipe = 419,
		LenovoLegionGo_LeftPad_Click = 420,
		LenovoLegionGo_LeftPad_DPadNorth = 421,
		LenovoLegionGo_LeftPad_DPadSouth = 422,
		LenovoLegionGo_LeftPad_DPadWest = 423,
		LenovoLegionGo_LeftPad_DPadEast = 424,
		LenovoLegionGo_RightPad_Touch = 425,
		LenovoLegionGo_RightPad_Swipe = 426,
		LenovoLegionGo_RightPad_Click = 427,
		LenovoLegionGo_RightPad_DPadNorth = 428,
		LenovoLegionGo_RightPad_DPadSouth = 429,
		LenovoLegionGo_RightPad_DPadWest = 430,
		LenovoLegionGo_RightPad_DPadEast = 431,
		LenovoLegionGo_LT_SoftPull = 432,
		LenovoLegionGo_LT = 433,
		LenovoLegionGo_RT_SoftPull = 434,
		LenovoLegionGo_RT = 435,
		LenovoLegionGo_LeftStick_Move = 436,
		LenovoLegionGo_LS = 437,
		LenovoLegionGo_LeftStick_DPadNorth = 438,
		LenovoLegionGo_LeftStick_DPadSouth = 439,
		LenovoLegionGo_LeftStick_DPadWest = 440,
		LenovoLegionGo_LeftStick_DPadEast = 441,
		LenovoLegionGo_RightStick_Move = 442,
		LenovoLegionGo_RS = 443,
		LenovoLegionGo_RightStick_DPadNorth = 444,
		LenovoLegionGo_RightStick_DPadSouth = 445,
		LenovoLegionGo_RightStick_DPadWest = 446,
		LenovoLegionGo_RightStick_DPadEast = 447,
		LenovoLegionGo_Y1 = 448,
		LenovoLegionGo_Y2 = 449,
		LenovoLegionGo_DPad_Move = 450,
		LenovoLegionGo_DPad_North = 451,
		LenovoLegionGo_DPad_South = 452,
		LenovoLegionGo_DPad_West = 453,
		LenovoLegionGo_DPad_East = 454,
		LenovoLegionGo_Gyro_Move = 455,
		LenovoLegionGo_Gyro_Pitch = 456,
		LenovoLegionGo_Gyro_Yaw = 457,
		LenovoLegionGo_Gyro_Roll = 458,
		LenovoLegionGo_Reserved1 = 459,
		LenovoLegionGo_Reserved2 = 460,
		LenovoLegionGo_Reserved3 = 461,
		LenovoLegionGo_Reserved4 = 462,
		LenovoLegionGo_Reserved5 = 463,
		LenovoLegionGo_Reserved6 = 464,
		LenovoLegionGo_Reserved7 = 465,
		LenovoLegionGo_Reserved8 = 466,
		LenovoLegionGo_Reserved9 = 467,
		LenovoLegionGo_Reserved10 = 468,
		LenovoLegionGo_Reserved11 = 469,
		LenovoLegionGo_Reserved12 = 470,
		LenovoLegionGo_Reserved13 = 471,
		LenovoLegionGo_Reserved14 = 472,
		LenovoLegionGo_Reserved15 = 473,
		LenovoLegionGo_Reserved16 = 474,
		LenovoLegionGo_Reserved17 = 475,
		LenovoLegionGo_Reserved18 = 476,
		LenovoLegionGo_Reserved19 = 477,
		LenovoLegionGo_Reserved20 = 478,
		Generic_L4 = 479,
		Generic_R4 = 480,
		Generic_L5 = 481,
		Generic_R5 = 482,
		Generic_PL = 483,
		Generic_PR = 484,
		Generic_C = 485,
		Generic_Z = 486,
		Generic_MISC1 = 487,
		Generic_MISC2 = 488,
		Generic_MISC3 = 489,
		Generic_MISC4 = 490,
		Generic_MISC5 = 491,
		Generic_MISC6 = 492,
		Generic_MISC7 = 493,
		Generic_MISC8 = 494,
		Switch2_A = 495,
		Switch2_B = 496,
		Switch2_X = 497,
		Switch2_Y = 498,
		Switch2_LeftBumper = 499,
		Switch2_RightBumper = 500,
		Switch2_Plus = 501,
		Switch2_Minus = 502,
		Switch2_Capture = 503,
		Switch2_LeftTrigger_Pull = 504,
		Switch2_LeftTrigger_Click = 505,
		Switch2_RightTrigger_Pull = 506,
		Switch2_RightTrigger_Click = 507,
		Switch2_LeftStick_Move = 508,
		Switch2_LeftStick_Click = 509,
		Switch2_LeftStick_DPadNorth = 510,
		Switch2_LeftStick_DPadSouth = 511,
		Switch2_LeftStick_DPadWest = 512,
		Switch2_LeftStick_DPadEast = 513,
		Switch2_RightStick_Move = 514,
		Switch2_RightStick_Click = 515,
		Switch2_RightStick_DPadNorth = 516,
		Switch2_RightStick_DPadSouth = 517,
		Switch2_RightStick_DPadWest = 518,
		Switch2_RightStick_DPadEast = 519,
		Switch2_DPad_Move = 520,
		Switch2_DPad_North = 521,
		Switch2_DPad_South = 522,
		Switch2_DPad_West = 523,
		Switch2_DPad_East = 524,
		Switch2_ProGyro_Move = 525,
		Switch2_ProGyro_Pitch = 526,
		Switch2_ProGyro_Yaw = 527,
		Switch2_ProGyro_Roll = 528,
		Switch2_GL = 529,
		Switch2_GR = 530,
		Switch2_C = 531,
		Switch2_Reserved1 = 532,
		Switch2_Reserved2 = 533,
		Switch2_Reserved3 = 534,
		Switch2_Reserved4 = 535,
		Switch2_Reserved5 = 536,
		Switch2_Reserved6 = 537,
		Switch2_Reserved7 = 538,
		Switch2_Reserved8 = 539,
		Switch2_Reserved9 = 540,
		Switch2_Reserved10 = 541,
		SteamController2026_A = 542,
		SteamController2026_B = 543,
		SteamController2026_X = 544,
		SteamController2026_Y = 545,
		SteamController2026_L1 = 546,
		SteamController2026_R1 = 547,
		SteamController2026_Menu = 548,
		SteamController2026_View = 549,
		SteamController2026_LeftPad_Touch = 550,
		SteamController2026_LeftPad_Swipe = 551,
		SteamController2026_LeftPad_Click = 552,
		SteamController2026_LeftPad_DPadNorth = 553,
		SteamController2026_LeftPad_DPadSouth = 554,
		SteamController2026_LeftPad_DPadWest = 555,
		SteamController2026_LeftPad_DPadEast = 556,
		SteamController2026_RightPad_Touch = 557,
		SteamController2026_RightPad_Swipe = 558,
		SteamController2026_RightPad_Click = 559,
		SteamController2026_RightPad_DPadNorth = 560,
		SteamController2026_RightPad_DPadSouth = 561,
		SteamController2026_RightPad_DPadWest = 562,
		SteamController2026_RightPad_DPadEast = 563,
		SteamController2026_L2_SoftPull = 564,
		SteamController2026_L2 = 565,
		SteamController2026_R2_SoftPull = 566,
		SteamController2026_R2 = 567,
		SteamController2026_LeftStick_Move = 568,
		SteamController2026_L3 = 569,
		SteamController2026_LeftStick_DPadNorth = 570,
		SteamController2026_LeftStick_DPadSouth = 571,
		SteamController2026_LeftStick_DPadWest = 572,
		SteamController2026_LeftStick_DPadEast = 573,
		SteamController2026_LeftStick_Touch = 574,
		SteamController2026_RightStick_Move = 575,
		SteamController2026_R3 = 576,
		SteamController2026_RightStick_DPadNorth = 577,
		SteamController2026_RightStick_DPadSouth = 578,
		SteamController2026_RightStick_DPadWest = 579,
		SteamController2026_RightStick_DPadEast = 580,
		SteamController2026_RightStick_Touch = 581,
		SteamController2026_L4 = 582,
		SteamController2026_R4 = 583,
		SteamController2026_L5 = 584,
		SteamController2026_R5 = 585,
		SteamController2026_DPad_Move = 586,
		SteamController2026_DPad_North = 587,
		SteamController2026_DPad_South = 588,
		SteamController2026_DPad_West = 589,
		SteamController2026_DPad_East = 590,
		SteamController2026_Gyro_Move = 591,
		SteamController2026_Gyro_Pitch = 592,
		SteamController2026_Gyro_Yaw = 593,
		SteamController2026_Gyro_Roll = 594,
		SteamController2026_LGrip = 595,
		SteamController2026_RGrip = 596,
		SteamController2026_Reserved1 = 597,
		SteamController2026_Reserved2 = 598,
		SteamController2026_Reserved3 = 599,
		SteamController2026_Reserved4 = 600,
		SteamController2026_Reserved5 = 601,
		SteamController2026_Reserved6 = 602,
		SteamController2026_Reserved7 = 603,
		SteamController2026_Reserved8 = 604,
		SteamController2026_Reserved9 = 605,
		SteamController2026_Reserved10 = 606,
		SteamController2026_Reserved11 = 607,
		SteamController2026_Reserved12 = 608,
		SteamController2026_Reserved13 = 609,
		SteamController2026_Reserved14 = 610,
		SteamController2026_Reserved15 = 611,
		SteamController2026_Reserved16 = 612,
		SteamController2026_Reserved17 = 613,
		SteamController2026_Reserved18 = 614,
		SteamController2026_Reserved19 = 615,
		SteamController2026_Reserved20 = 616,
		SteamFrameController_A_Click = 617,
		SteamFrameController_A_Touch = 618,
		SteamFrameController_B_Click = 619,
		SteamFrameController_B_Touch = 620,
		SteamFrameController_X_Click = 621,
		SteamFrameController_X_Touch = 622,
		SteamFrameController_Y_Click = 623,
		SteamFrameController_Y_Touch = 624,
		SteamFrameController_LeftTrigger_Pull = 625,
		SteamFrameController_LeftTrigger_Click = 626,
		SteamFrameController_LeftTrigger_Touch = 627,
		SteamFrameController_RightTrigger_Pull = 628,
		SteamFrameController_RightTrigger_Click = 629,
		SteamFrameController_RightTrigger_Touch = 630,
		SteamFrameController_Menu_Click = 631,
		SteamFrameController_Menu_Touch = 632,
		SteamFrameController_View_Click = 633,
		SteamFrameController_View_Touch = 634,
		SteamFrameController_LeftBumper_Click = 635,
		SteamFrameController_LeftBumper_Touch = 636,
		SteamFrameController_RightBumper_Click = 637,
		SteamFrameController_RightBumper_Touch = 638,
		SteamFrameController_LeftStick_Move = 639,
		SteamFrameController_LeftStick_Click = 640,
		SteamFrameController_LeftStick_DPadNorth = 641,
		SteamFrameController_LeftStick_DPadSouth = 642,
		SteamFrameController_LeftStick_DPadWest = 643,
		SteamFrameController_LeftStick_DPadEast = 644,
		SteamFrameController_LeftStick_Touch = 645,
		SteamFrameController_RightStick_Move = 646,
		SteamFrameController_RightStick_Click = 647,
		SteamFrameController_RightStick_DPadNorth = 648,
		SteamFrameController_RightStick_DPadSouth = 649,
		SteamFrameController_RightStick_DPadWest = 650,
		SteamFrameController_RightStick_DPadEast = 651,
		SteamFrameController_RightStick_Touch = 652,
		SteamFrameController_DPad_Move = 653,
		SteamFrameController_DPad_North = 654,
		SteamFrameController_DPad_South = 655,
		SteamFrameController_DPad_West = 656,
		SteamFrameController_DPad_East = 657,
		SteamFrameController_DPad_Touch = 658,
		SteamFrameController_LeftGyro_Move = 659,
		SteamFrameController_LeftGyro_Pitch = 660,
		SteamFrameController_LeftGyro_Yaw = 661,
		SteamFrameController_LeftGyro_Roll = 662,
		SteamFrameController_RightGyro_Move = 663,
		SteamFrameController_RightGyro_Pitch = 664,
		SteamFrameController_RightGyro_Yaw = 665,
		SteamFrameController_RightGyro_Roll = 666,
		SteamFrameController_LeftGrip_Pull = 667,
		SteamFrameController_LeftGrip_Click = 668,
		SteamFrameController_LeftGrip_Touch = 669,
		SteamFrameController_RightGrip_Pull = 670,
		SteamFrameController_RightGrip_Click = 671,
		SteamFrameController_RightGrip_Touch = 672,
		SteamFrameController_LeftThumbrest_Touch = 673,
		SteamFrameController_RightThumbrest_Touch = 674,
		SteamFrameController_Reserved1 = 675,
		SteamFrameController_Reserved2 = 676,
		SteamFrameController_Reserved3 = 677,
		SteamFrameController_Reserved4 = 678,
		SteamFrameController_Reserved5 = 679,
		SteamFrameController_Reserved6 = 680,
		SteamFrameController_Reserved7 = 681,
		SteamFrameController_Reserved8 = 682,
		SteamFrameController_Reserved9 = 683,
		SteamFrameController_Reserved10 = 684,
		SteamFrameController_Reserved11 = 685,
		SteamFrameController_Reserved12 = 686,
		SteamFrameController_Reserved13 = 687,
		SteamFrameController_Reserved14 = 688,
		SteamFrameController_Reserved15 = 689,
		SteamFrameController_Reserved16 = 690,
		SteamFrameController_Reserved17 = 691,
		SteamFrameController_Reserved18 = 692,
		SteamFrameController_Reserved19 = 693,
		SteamFrameController_Reserved20 = 694,
		Count = 695,
		MaximumPossibleValue = 32767,
	}
	
	//
	// EXboxOrigin
	//
	internal enum XboxOrigin : int
	{
		A = 0,
		B = 1,
		X = 2,
		Y = 3,
		LeftBumper = 4,
		RightBumper = 5,
		Menu = 6,
		View = 7,
		LeftTrigger_Pull = 8,
		LeftTrigger_Click = 9,
		RightTrigger_Pull = 10,
		RightTrigger_Click = 11,
		LeftStick_Move = 12,
		LeftStick_Click = 13,
		LeftStick_DPadNorth = 14,
		LeftStick_DPadSouth = 15,
		LeftStick_DPadWest = 16,
		LeftStick_DPadEast = 17,
		RightStick_Move = 18,
		RightStick_Click = 19,
		RightStick_DPadNorth = 20,
		RightStick_DPadSouth = 21,
		RightStick_DPadWest = 22,
		RightStick_DPadEast = 23,
		DPad_North = 24,
		DPad_South = 25,
		DPad_West = 26,
		DPad_East = 27,
		Count = 28,
	}
	
	//
	// ESteamControllerPad
	//
	internal enum SteamControllerPad : int
	{
		Pad_Left = 0,
		Pad_Right = 1,
		Pad_Both = 2,
		Grip_Left = 3,
		Grip_Right = 4,
		Grip_Both = 5,
	}
	
	//
	// EControllerHapticLocation
	//
	public enum ControllerHapticLocation : int
	{
		Left = 1,
		Right = 2,
		Both = 3,
	}
	
	//
	// EControllerHapticType
	//
	internal enum ControllerHapticType : int
	{
		Off = 0,
		Tick = 1,
		Click = 2,
	}
	
	//
	// ESteamInputType
	//
	public enum InputType : int
	{
		Unknown = 0,
		SteamController = 1,
		XBox360Controller = 2,
		XBoxOneController = 3,
		GenericGamepad = 4,
		PS4Controller = 5,
		AppleMFiController = 6,
		AndroidController = 7,
		SwitchJoyConPair = 8,
		SwitchJoyConSingle = 9,
		SwitchProController = 10,
		MobileTouch = 11,
		PS3Controller = 12,
		PS5Controller = 13,
		SteamDeckController = 14,
		SteamOSHandheld = 15,
		Switch2ProController = 16,
		SteamController2026 = 17,
		SteamFrameControllerPair = 18,
		Count = 19,
		MaximumPossibleValue = 255,
	}
	
	//
	// ESteamInputConfigurationEnableType
	//
	internal enum SteamInputConfigurationEnableType : int
	{
		None = 0,
		Playstation = 1,
		Xbox = 2,
		Generic = 4,
		Switch = 8,
	}
	
	//
	// ESteamInputLEDFlag
	//
	internal enum SteamInputLEDFlag : int
	{
		SetColor = 0,
		RestoreUserDefault = 1,
	}
	
	//
	// ESteamInputGlyphSize
	//
	public enum GlyphSize : int
	{
		Small = 0,
		Medium = 1,
		Large = 2,
		Count = 3,
	}
	
	//
	// ESteamInputGlyphStyle
	//
	internal enum SteamInputGlyphStyle : int
	{
		Knockout = 0,
		Light = 1,
		Dark = 2,
		NeutralColorABXY = 16,
		SolidABXY = 32,
	}
	
	//
	// ESteamInputActionEventType
	//
	internal enum SteamInputActionEventType : int
	{
		DigitalAction = 0,
		AnalogAction = 1,
	}
	
	//
	// EControllerActionOrigin
	//
	internal enum ControllerActionOrigin : int
	{
		None = 0,
		A = 1,
		B = 2,
		X = 3,
		Y = 4,
		LeftBumper = 5,
		RightBumper = 6,
		LeftGrip = 7,
		RightGrip = 8,
		Start = 9,
		Back = 10,
		LeftPad_Touch = 11,
		LeftPad_Swipe = 12,
		LeftPad_Click = 13,
		LeftPad_DPadNorth = 14,
		LeftPad_DPadSouth = 15,
		LeftPad_DPadWest = 16,
		LeftPad_DPadEast = 17,
		RightPad_Touch = 18,
		RightPad_Swipe = 19,
		RightPad_Click = 20,
		RightPad_DPadNorth = 21,
		RightPad_DPadSouth = 22,
		RightPad_DPadWest = 23,
		RightPad_DPadEast = 24,
		LeftTrigger_Pull = 25,
		LeftTrigger_Click = 26,
		RightTrigger_Pull = 27,
		RightTrigger_Click = 28,
		LeftStick_Move = 29,
		LeftStick_Click = 30,
		LeftStick_DPadNorth = 31,
		LeftStick_DPadSouth = 32,
		LeftStick_DPadWest = 33,
		LeftStick_DPadEast = 34,
		Gyro_Move = 35,
		Gyro_Pitch = 36,
		Gyro_Yaw = 37,
		Gyro_Roll = 38,
		PS4_X = 39,
		PS4_Circle = 40,
		PS4_Triangle = 41,
		PS4_Square = 42,
		PS4_LeftBumper = 43,
		PS4_RightBumper = 44,
		PS4_Options = 45,
		PS4_Share = 46,
		PS4_LeftPad_Touch = 47,
		PS4_LeftPad_Swipe = 48,
		PS4_LeftPad_Click = 49,
		PS4_LeftPad_DPadNorth = 50,
		PS4_LeftPad_DPadSouth = 51,
		PS4_LeftPad_DPadWest = 52,
		PS4_LeftPad_DPadEast = 53,
		PS4_RightPad_Touch = 54,
		PS4_RightPad_Swipe = 55,
		PS4_RightPad_Click = 56,
		PS4_RightPad_DPadNorth = 57,
		PS4_RightPad_DPadSouth = 58,
		PS4_RightPad_DPadWest = 59,
		PS4_RightPad_DPadEast = 60,
		PS4_CenterPad_Touch = 61,
		PS4_CenterPad_Swipe = 62,
		PS4_CenterPad_Click = 63,
		PS4_CenterPad_DPadNorth = 64,
		PS4_CenterPad_DPadSouth = 65,
		PS4_CenterPad_DPadWest = 66,
		PS4_CenterPad_DPadEast = 67,
		PS4_LeftTrigger_Pull = 68,
		PS4_LeftTrigger_Click = 69,
		PS4_RightTrigger_Pull = 70,
		PS4_RightTrigger_Click = 71,
		PS4_LeftStick_Move = 72,
		PS4_LeftStick_Click = 73,
		PS4_LeftStick_DPadNorth = 74,
		PS4_LeftStick_DPadSouth = 75,
		PS4_LeftStick_DPadWest = 76,
		PS4_LeftStick_DPadEast = 77,
		PS4_RightStick_Move = 78,
		PS4_RightStick_Click = 79,
		PS4_RightStick_DPadNorth = 80,
		PS4_RightStick_DPadSouth = 81,
		PS4_RightStick_DPadWest = 82,
		PS4_RightStick_DPadEast = 83,
		PS4_DPad_North = 84,
		PS4_DPad_South = 85,
		PS4_DPad_West = 86,
		PS4_DPad_East = 87,
		PS4_Gyro_Move = 88,
		PS4_Gyro_Pitch = 89,
		PS4_Gyro_Yaw = 90,
		PS4_Gyro_Roll = 91,
		XBoxOne_A = 92,
		XBoxOne_B = 93,
		XBoxOne_X = 94,
		XBoxOne_Y = 95,
		XBoxOne_LeftBumper = 96,
		XBoxOne_RightBumper = 97,
		XBoxOne_Menu = 98,
		XBoxOne_View = 99,
		XBoxOne_LeftTrigger_Pull = 100,
		XBoxOne_LeftTrigger_Click = 101,
		XBoxOne_RightTrigger_Pull = 102,
		XBoxOne_RightTrigger_Click = 103,
		XBoxOne_LeftStick_Move = 104,
		XBoxOne_LeftStick_Click = 105,
		XBoxOne_LeftStick_DPadNorth = 106,
		XBoxOne_LeftStick_DPadSouth = 107,
		XBoxOne_LeftStick_DPadWest = 108,
		XBoxOne_LeftStick_DPadEast = 109,
		XBoxOne_RightStick_Move = 110,
		XBoxOne_RightStick_Click = 111,
		XBoxOne_RightStick_DPadNorth = 112,
		XBoxOne_RightStick_DPadSouth = 113,
		XBoxOne_RightStick_DPadWest = 114,
		XBoxOne_RightStick_DPadEast = 115,
		XBoxOne_DPad_North = 116,
		XBoxOne_DPad_South = 117,
		XBoxOne_DPad_West = 118,
		XBoxOne_DPad_East = 119,
		XBox360_A = 120,
		XBox360_B = 121,
		XBox360_X = 122,
		XBox360_Y = 123,
		XBox360_LeftBumper = 124,
		XBox360_RightBumper = 125,
		XBox360_Start = 126,
		XBox360_Back = 127,
		XBox360_LeftTrigger_Pull = 128,
		XBox360_LeftTrigger_Click = 129,
		XBox360_RightTrigger_Pull = 130,
		XBox360_RightTrigger_Click = 131,
		XBox360_LeftStick_Move = 132,
		XBox360_LeftStick_Click = 133,
		XBox360_LeftStick_DPadNorth = 134,
		XBox360_LeftStick_DPadSouth = 135,
		XBox360_LeftStick_DPadWest = 136,
		XBox360_LeftStick_DPadEast = 137,
		XBox360_RightStick_Move = 138,
		XBox360_RightStick_Click = 139,
		XBox360_RightStick_DPadNorth = 140,
		XBox360_RightStick_DPadSouth = 141,
		XBox360_RightStick_DPadWest = 142,
		XBox360_RightStick_DPadEast = 143,
		XBox360_DPad_North = 144,
		XBox360_DPad_South = 145,
		XBox360_DPad_West = 146,
		XBox360_DPad_East = 147,
		SteamV2_A = 148,
		SteamV2_B = 149,
		SteamV2_X = 150,
		SteamV2_Y = 151,
		SteamV2_LeftBumper = 152,
		SteamV2_RightBumper = 153,
		SteamV2_LeftGrip_Lower = 154,
		SteamV2_LeftGrip_Upper = 155,
		SteamV2_RightGrip_Lower = 156,
		SteamV2_RightGrip_Upper = 157,
		SteamV2_LeftBumper_Pressure = 158,
		SteamV2_RightBumper_Pressure = 159,
		SteamV2_LeftGrip_Pressure = 160,
		SteamV2_RightGrip_Pressure = 161,
		SteamV2_LeftGrip_Upper_Pressure = 162,
		SteamV2_RightGrip_Upper_Pressure = 163,
		SteamV2_Start = 164,
		SteamV2_Back = 165,
		SteamV2_LeftPad_Touch = 166,
		SteamV2_LeftPad_Swipe = 167,
		SteamV2_LeftPad_Click = 168,
		SteamV2_LeftPad_Pressure = 169,
		SteamV2_LeftPad_DPadNorth = 170,
		SteamV2_LeftPad_DPadSouth = 171,
		SteamV2_LeftPad_DPadWest = 172,
		SteamV2_LeftPad_DPadEast = 173,
		SteamV2_RightPad_Touch = 174,
		SteamV2_RightPad_Swipe = 175,
		SteamV2_RightPad_Click = 176,
		SteamV2_RightPad_Pressure = 177,
		SteamV2_RightPad_DPadNorth = 178,
		SteamV2_RightPad_DPadSouth = 179,
		SteamV2_RightPad_DPadWest = 180,
		SteamV2_RightPad_DPadEast = 181,
		SteamV2_LeftTrigger_Pull = 182,
		SteamV2_LeftTrigger_Click = 183,
		SteamV2_RightTrigger_Pull = 184,
		SteamV2_RightTrigger_Click = 185,
		SteamV2_LeftStick_Move = 186,
		SteamV2_LeftStick_Click = 187,
		SteamV2_LeftStick_DPadNorth = 188,
		SteamV2_LeftStick_DPadSouth = 189,
		SteamV2_LeftStick_DPadWest = 190,
		SteamV2_LeftStick_DPadEast = 191,
		SteamV2_Gyro_Move = 192,
		SteamV2_Gyro_Pitch = 193,
		SteamV2_Gyro_Yaw = 194,
		SteamV2_Gyro_Roll = 195,
		Switch_A = 196,
		Switch_B = 197,
		Switch_X = 198,
		Switch_Y = 199,
		Switch_LeftBumper = 200,
		Switch_RightBumper = 201,
		Switch_Plus = 202,
		Switch_Minus = 203,
		Switch_Capture = 204,
		Switch_LeftTrigger_Pull = 205,
		Switch_LeftTrigger_Click = 206,
		Switch_RightTrigger_Pull = 207,
		Switch_RightTrigger_Click = 208,
		Switch_LeftStick_Move = 209,
		Switch_LeftStick_Click = 210,
		Switch_LeftStick_DPadNorth = 211,
		Switch_LeftStick_DPadSouth = 212,
		Switch_LeftStick_DPadWest = 213,
		Switch_LeftStick_DPadEast = 214,
		Switch_RightStick_Move = 215,
		Switch_RightStick_Click = 216,
		Switch_RightStick_DPadNorth = 217,
		Switch_RightStick_DPadSouth = 218,
		Switch_RightStick_DPadWest = 219,
		Switch_RightStick_DPadEast = 220,
		Switch_DPad_North = 221,
		Switch_DPad_South = 222,
		Switch_DPad_West = 223,
		Switch_DPad_East = 224,
		Switch_ProGyro_Move = 225,
		Switch_ProGyro_Pitch = 226,
		Switch_ProGyro_Yaw = 227,
		Switch_ProGyro_Roll = 228,
		Switch_RightGyro_Move = 229,
		Switch_RightGyro_Pitch = 230,
		Switch_RightGyro_Yaw = 231,
		Switch_RightGyro_Roll = 232,
		Switch_LeftGyro_Move = 233,
		Switch_LeftGyro_Pitch = 234,
		Switch_LeftGyro_Yaw = 235,
		Switch_LeftGyro_Roll = 236,
		Switch_LeftGrip_Lower = 237,
		Switch_LeftGrip_Upper = 238,
		Switch_RightGrip_Lower = 239,
		Switch_RightGrip_Upper = 240,
		PS4_DPad_Move = 241,
		XBoxOne_DPad_Move = 242,
		XBox360_DPad_Move = 243,
		Switch_DPad_Move = 244,
		PS5_X = 245,
		PS5_Circle = 246,
		PS5_Triangle = 247,
		PS5_Square = 248,
		PS5_LeftBumper = 249,
		PS5_RightBumper = 250,
		PS5_Option = 251,
		PS5_Create = 252,
		PS5_Mute = 253,
		PS5_LeftPad_Touch = 254,
		PS5_LeftPad_Swipe = 255,
		PS5_LeftPad_Click = 256,
		PS5_LeftPad_DPadNorth = 257,
		PS5_LeftPad_DPadSouth = 258,
		PS5_LeftPad_DPadWest = 259,
		PS5_LeftPad_DPadEast = 260,
		PS5_RightPad_Touch = 261,
		PS5_RightPad_Swipe = 262,
		PS5_RightPad_Click = 263,
		PS5_RightPad_DPadNorth = 264,
		PS5_RightPad_DPadSouth = 265,
		PS5_RightPad_DPadWest = 266,
		PS5_RightPad_DPadEast = 267,
		PS5_CenterPad_Touch = 268,
		PS5_CenterPad_Swipe = 269,
		PS5_CenterPad_Click = 270,
		PS5_CenterPad_DPadNorth = 271,
		PS5_CenterPad_DPadSouth = 272,
		PS5_CenterPad_DPadWest = 273,
		PS5_CenterPad_DPadEast = 274,
		PS5_LeftTrigger_Pull = 275,
		PS5_LeftTrigger_Click = 276,
		PS5_RightTrigger_Pull = 277,
		PS5_RightTrigger_Click = 278,
		PS5_LeftStick_Move = 279,
		PS5_LeftStick_Click = 280,
		PS5_LeftStick_DPadNorth = 281,
		PS5_LeftStick_DPadSouth = 282,
		PS5_LeftStick_DPadWest = 283,
		PS5_LeftStick_DPadEast = 284,
		PS5_RightStick_Move = 285,
		PS5_RightStick_Click = 286,
		PS5_RightStick_DPadNorth = 287,
		PS5_RightStick_DPadSouth = 288,
		PS5_RightStick_DPadWest = 289,
		PS5_RightStick_DPadEast = 290,
		PS5_DPad_Move = 291,
		PS5_DPad_North = 292,
		PS5_DPad_South = 293,
		PS5_DPad_West = 294,
		PS5_DPad_East = 295,
		PS5_Gyro_Move = 296,
		PS5_Gyro_Pitch = 297,
		PS5_Gyro_Yaw = 298,
		PS5_Gyro_Roll = 299,
		XBoxOne_LeftGrip_Lower = 300,
		XBoxOne_LeftGrip_Upper = 301,
		XBoxOne_RightGrip_Lower = 302,
		XBoxOne_RightGrip_Upper = 303,
		XBoxOne_Share = 304,
		SteamDeck_A = 305,
		SteamDeck_B = 306,
		SteamDeck_X = 307,
		SteamDeck_Y = 308,
		SteamDeck_L1 = 309,
		SteamDeck_R1 = 310,
		SteamDeck_Menu = 311,
		SteamDeck_View = 312,
		SteamDeck_LeftPad_Touch = 313,
		SteamDeck_LeftPad_Swipe = 314,
		SteamDeck_LeftPad_Click = 315,
		SteamDeck_LeftPad_DPadNorth = 316,
		SteamDeck_LeftPad_DPadSouth = 317,
		SteamDeck_LeftPad_DPadWest = 318,
		SteamDeck_LeftPad_DPadEast = 319,
		SteamDeck_RightPad_Touch = 320,
		SteamDeck_RightPad_Swipe = 321,
		SteamDeck_RightPad_Click = 322,
		SteamDeck_RightPad_DPadNorth = 323,
		SteamDeck_RightPad_DPadSouth = 324,
		SteamDeck_RightPad_DPadWest = 325,
		SteamDeck_RightPad_DPadEast = 326,
		SteamDeck_L2_SoftPull = 327,
		SteamDeck_L2 = 328,
		SteamDeck_R2_SoftPull = 329,
		SteamDeck_R2 = 330,
		SteamDeck_LeftStick_Move = 331,
		SteamDeck_L3 = 332,
		SteamDeck_LeftStick_DPadNorth = 333,
		SteamDeck_LeftStick_DPadSouth = 334,
		SteamDeck_LeftStick_DPadWest = 335,
		SteamDeck_LeftStick_DPadEast = 336,
		SteamDeck_LeftStick_Touch = 337,
		SteamDeck_RightStick_Move = 338,
		SteamDeck_R3 = 339,
		SteamDeck_RightStick_DPadNorth = 340,
		SteamDeck_RightStick_DPadSouth = 341,
		SteamDeck_RightStick_DPadWest = 342,
		SteamDeck_RightStick_DPadEast = 343,
		SteamDeck_RightStick_Touch = 344,
		SteamDeck_L4 = 345,
		SteamDeck_R4 = 346,
		SteamDeck_L5 = 347,
		SteamDeck_R5 = 348,
		SteamDeck_DPad_Move = 349,
		SteamDeck_DPad_North = 350,
		SteamDeck_DPad_South = 351,
		SteamDeck_DPad_West = 352,
		SteamDeck_DPad_East = 353,
		SteamDeck_Gyro_Move = 354,
		SteamDeck_Gyro_Pitch = 355,
		SteamDeck_Gyro_Yaw = 356,
		SteamDeck_Gyro_Roll = 357,
		SteamDeck_Reserved1 = 358,
		SteamDeck_Reserved2 = 359,
		SteamDeck_Reserved3 = 360,
		SteamDeck_Reserved4 = 361,
		SteamDeck_Reserved5 = 362,
		SteamDeck_Reserved6 = 363,
		SteamDeck_Reserved7 = 364,
		SteamDeck_Reserved8 = 365,
		SteamDeck_Reserved9 = 366,
		SteamDeck_Reserved10 = 367,
		SteamDeck_Reserved11 = 368,
		SteamDeck_Reserved12 = 369,
		SteamDeck_Reserved13 = 370,
		SteamDeck_Reserved14 = 371,
		SteamDeck_Reserved15 = 372,
		SteamDeck_Reserved16 = 373,
		SteamDeck_Reserved17 = 374,
		SteamDeck_Reserved18 = 375,
		SteamDeck_Reserved19 = 376,
		SteamDeck_Reserved20 = 377,
		Switch_JoyConButton_N = 378,
		Switch_JoyConButton_E = 379,
		Switch_JoyConButton_S = 380,
		Switch_JoyConButton_W = 381,
		PS5_LeftGrip = 382,
		PS5_RightGrip = 383,
		PS5_LeftFn = 384,
		PS5_RightFn = 385,
		Horipad_M1 = 386,
		Horipad_M2 = 387,
		Horipad_L4 = 388,
		Horipad_R4 = 389,
		LenovoLegionGo_A = 390,
		LenovoLegionGo_B = 391,
		LenovoLegionGo_X = 392,
		LenovoLegionGo_Y = 393,
		LenovoLegionGo_LB = 394,
		LenovoLegionGo_RB = 395,
		LenovoLegionGo_Menu = 396,
		LenovoLegionGo_View = 397,
		LenovoLegionGo_LeftPad_Touch = 398,
		LenovoLegionGo_LeftPad_Swipe = 399,
		LenovoLegionGo_LeftPad_Click = 400,
		LenovoLegionGo_LeftPad_DPadNorth = 401,
		LenovoLegionGo_LeftPad_DPadSouth = 402,
		LenovoLegionGo_LeftPad_DPadWest = 403,
		LenovoLegionGo_LeftPad_DPadEast = 404,
		LenovoLegionGo_RightPad_Touch = 405,
		LenovoLegionGo_RightPad_Swipe = 406,
		LenovoLegionGo_RightPad_Click = 407,
		LenovoLegionGo_RightPad_DPadNorth = 408,
		LenovoLegionGo_RightPad_DPadSouth = 409,
		LenovoLegionGo_RightPad_DPadWest = 410,
		LenovoLegionGo_RightPad_DPadEast = 411,
		LenovoLegionGo_LT_SoftPull = 412,
		LenovoLegionGo_LT = 413,
		LenovoLegionGo_RT_SoftPull = 414,
		LenovoLegionGo_RT = 415,
		LenovoLegionGo_LeftStick_Move = 416,
		LenovoLegionGo_LS = 417,
		LenovoLegionGo_LeftStick_DPadNorth = 418,
		LenovoLegionGo_LeftStick_DPadSouth = 419,
		LenovoLegionGo_LeftStick_DPadWest = 420,
		LenovoLegionGo_LeftStick_DPadEast = 421,
		LenovoLegionGo_RightStick_Move = 422,
		LenovoLegionGo_RS = 423,
		LenovoLegionGo_RightStick_DPadNorth = 424,
		LenovoLegionGo_RightStick_DPadSouth = 425,
		LenovoLegionGo_RightStick_DPadWest = 426,
		LenovoLegionGo_RightStick_DPadEast = 427,
		LenovoLegionGo_Y1 = 428,
		LenovoLegionGo_Y2 = 429,
		LenovoLegionGo_DPad_Move = 430,
		LenovoLegionGo_DPad_North = 431,
		LenovoLegionGo_DPad_South = 432,
		LenovoLegionGo_DPad_West = 433,
		LenovoLegionGo_DPad_East = 434,
		LenovoLegionGo_Gyro_Move = 435,
		LenovoLegionGo_Gyro_Pitch = 436,
		LenovoLegionGo_Gyro_Yaw = 437,
		LenovoLegionGo_Gyro_Roll = 438,
		LenovoLegionGo_Reserved1 = 439,
		LenovoLegionGo_Reserved2 = 440,
		LenovoLegionGo_Reserved3 = 441,
		LenovoLegionGo_Reserved4 = 442,
		LenovoLegionGo_Reserved5 = 443,
		LenovoLegionGo_Reserved6 = 444,
		LenovoLegionGo_Reserved7 = 445,
		LenovoLegionGo_Reserved8 = 446,
		LenovoLegionGo_Reserved9 = 447,
		LenovoLegionGo_Reserved10 = 448,
		LenovoLegionGo_Reserved11 = 449,
		LenovoLegionGo_Reserved12 = 450,
		LenovoLegionGo_Reserved13 = 451,
		LenovoLegionGo_Reserved14 = 452,
		LenovoLegionGo_Reserved15 = 453,
		LenovoLegionGo_Reserved16 = 454,
		LenovoLegionGo_Reserved17 = 455,
		LenovoLegionGo_Reserved18 = 456,
		LenovoLegionGo_Reserved19 = 457,
		LenovoLegionGo_Reserved20 = 458,
		Generic_L4 = 459,
		Generic_R4 = 460,
		Generic_L5 = 461,
		Generic_R5 = 462,
		Generic_PL = 463,
		Generic_PR = 464,
		Generic_C = 465,
		Generic_Z = 466,
		Generic_MISC1 = 467,
		Generic_MISC2 = 468,
		Generic_MISC3 = 469,
		Generic_MISC4 = 470,
		Generic_MISC5 = 471,
		Generic_MISC6 = 472,
		Generic_MISC7 = 473,
		Generic_MISC8 = 474,
		Switch2_A = 475,
		Switch2_B = 476,
		Switch2_X = 477,
		Switch2_Y = 478,
		Switch2_LeftBumper = 479,
		Switch2_RightBumper = 480,
		Switch2_Plus = 481,
		Switch2_Minus = 482,
		Switch2_Capture = 483,
		Switch2_LeftTrigger_Pull = 484,
		Switch2_LeftTrigger_Click = 485,
		Switch2_RightTrigger_Pull = 486,
		Switch2_RightTrigger_Click = 487,
		Switch2_LeftStick_Move = 488,
		Switch2_LeftStick_Click = 489,
		Switch2_LeftStick_DPadNorth = 490,
		Switch2_LeftStick_DPadSouth = 491,
		Switch2_LeftStick_DPadWest = 492,
		Switch2_LeftStick_DPadEast = 493,
		Switch2_RightStick_Move = 494,
		Switch2_RightStick_Click = 495,
		Switch2_RightStick_DPadNorth = 496,
		Switch2_RightStick_DPadSouth = 497,
		Switch2_RightStick_DPadWest = 498,
		Switch2_RightStick_DPadEast = 499,
		Switch2_DPad_Move = 500,
		Switch2_DPad_North = 501,
		Switch2_DPad_South = 502,
		Switch2_DPad_West = 503,
		Switch2_DPad_East = 504,
		Switch2_ProGyro_Move = 505,
		Switch2_ProGyro_Pitch = 506,
		Switch2_ProGyro_Yaw = 507,
		Switch2_ProGyro_Roll = 508,
		Switch2_GL = 509,
		Switch2_GR = 510,
		Switch2_C = 511,
		Switch2_Reserved1 = 512,
		Switch2_Reserved2 = 513,
		Switch2_Reserved3 = 514,
		Switch2_Reserved4 = 515,
		Switch2_Reserved5 = 516,
		Switch2_Reserved6 = 517,
		Switch2_Reserved7 = 518,
		Switch2_Reserved8 = 519,
		Switch2_Reserved9 = 520,
		Switch2_Reserved10 = 521,
		SteamController2026_A = 522,
		SteamController2026_B = 523,
		SteamController2026_X = 524,
		SteamController2026_Y = 525,
		SteamController2026_L1 = 526,
		SteamController2026_R1 = 527,
		SteamController2026_Menu = 528,
		SteamController2026_View = 529,
		SteamController2026_LeftPad_Touch = 530,
		SteamController2026_LeftPad_Swipe = 531,
		SteamController2026_LeftPad_Click = 532,
		SteamController2026_LeftPad_DPadNorth = 533,
		SteamController2026_LeftPad_DPadSouth = 534,
		SteamController2026_LeftPad_DPadWest = 535,
		SteamController2026_LeftPad_DPadEast = 536,
		SteamController2026_RightPad_Touch = 537,
		SteamController2026_RightPad_Swipe = 538,
		SteamController2026_RightPad_Click = 539,
		SteamController2026_RightPad_DPadNorth = 540,
		SteamController2026_RightPad_DPadSouth = 541,
		SteamController2026_RightPad_DPadWest = 542,
		SteamController2026_RightPad_DPadEast = 543,
		SteamController2026_L2_SoftPull = 544,
		SteamController2026_L2 = 545,
		SteamController2026_R2_SoftPull = 546,
		SteamController2026_R2 = 547,
		SteamController2026_LeftStick_Move = 548,
		SteamController2026_L3 = 549,
		SteamController2026_LeftStick_DPadNorth = 550,
		SteamController2026_LeftStick_DPadSouth = 551,
		SteamController2026_LeftStick_DPadWest = 552,
		SteamController2026_LeftStick_DPadEast = 553,
		SteamController2026_LeftStick_Touch = 554,
		SteamController2026_RightStick_Move = 555,
		SteamController2026_R3 = 556,
		SteamController2026_RightStick_DPadNorth = 557,
		SteamController2026_RightStick_DPadSouth = 558,
		SteamController2026_RightStick_DPadWest = 559,
		SteamController2026_RightStick_DPadEast = 560,
		SteamController2026_RightStick_Touch = 561,
		SteamController2026_L4 = 562,
		SteamController2026_R4 = 563,
		SteamController2026_L5 = 564,
		SteamController2026_R5 = 565,
		SteamController2026_DPad_Move = 566,
		SteamController2026_DPad_North = 567,
		SteamController2026_DPad_South = 568,
		SteamController2026_DPad_West = 569,
		SteamController2026_DPad_East = 570,
		SteamController2026_Gyro_Move = 571,
		SteamController2026_Gyro_Pitch = 572,
		SteamController2026_Gyro_Yaw = 573,
		SteamController2026_Gyro_Roll = 574,
		SteamController2026_LGrip = 575,
		SteamController2026_RGrip = 576,
		SteamController2026_Reserved1 = 577,
		SteamController2026_Reserved2 = 578,
		SteamController2026_Reserved3 = 579,
		SteamController2026_Reserved4 = 580,
		SteamController2026_Reserved5 = 581,
		SteamController2026_Reserved6 = 582,
		SteamController2026_Reserved7 = 583,
		SteamController2026_Reserved8 = 584,
		SteamController2026_Reserved9 = 585,
		SteamController2026_Reserved10 = 586,
		SteamController2026_Reserved11 = 587,
		SteamController2026_Reserved12 = 588,
		SteamController2026_Reserved13 = 589,
		SteamController2026_Reserved14 = 590,
		SteamController2026_Reserved15 = 591,
		SteamController2026_Reserved16 = 592,
		SteamController2026_Reserved17 = 593,
		SteamController2026_Reserved18 = 594,
		SteamController2026_Reserved19 = 595,
		SteamController2026_Reserved20 = 596,
		SteamFrameController_A_Click = 597,
		SteamFrameController_A_Touch = 598,
		SteamFrameController_B_Click = 599,
		SteamFrameController_B_Touch = 600,
		SteamFrameController_X_Click = 601,
		SteamFrameController_X_Touch = 602,
		SteamFrameController_Y_Click = 603,
		SteamFrameController_Y_Touch = 604,
		SteamFrameController_LeftTrigger_Pull = 605,
		SteamFrameController_LeftTrigger_Click = 606,
		SteamFrameController_LeftTrigger_Touch = 607,
		SteamFrameController_RightTrigger_Pull = 608,
		SteamFrameController_RightTrigger_Click = 609,
		SteamFrameController_RightTrigger_Touch = 610,
		SteamFrameController_Menu_Click = 611,
		SteamFrameController_Menu_Touch = 612,
		SteamFrameController_View_Click = 613,
		SteamFrameController_View_Touch = 614,
		SteamFrameController_LeftBumper_Click = 615,
		SteamFrameController_LeftBumper_Touch = 616,
		SteamFrameController_RightBumper_Click = 617,
		SteamFrameController_RightBumper_Touch = 618,
		SteamFrameController_LeftStick_Move = 619,
		SteamFrameController_LeftStick_Click = 620,
		SteamFrameController_LeftStick_DPadNorth = 621,
		SteamFrameController_LeftStick_DPadSouth = 622,
		SteamFrameController_LeftStick_DPadWest = 623,
		SteamFrameController_LeftStick_DPadEast = 624,
		SteamFrameController_LeftStick_Touch = 625,
		SteamFrameController_RightStick_Move = 626,
		SteamFrameController_RightStick_Click = 627,
		SteamFrameController_RightStick_DPadNorth = 628,
		SteamFrameController_RightStick_DPadSouth = 629,
		SteamFrameController_RightStick_DPadWest = 630,
		SteamFrameController_RightStick_DPadEast = 631,
		SteamFrameController_RightStick_Touch = 632,
		SteamFrameController_DPad_Move = 633,
		SteamFrameController_DPad_North = 634,
		SteamFrameController_DPad_South = 635,
		SteamFrameController_DPad_West = 636,
		SteamFrameController_DPad_East = 637,
		SteamFrameController_DPad_Touch = 638,
		SteamFrameController_LeftGyro_Move = 639,
		SteamFrameController_LeftGyro_Pitch = 640,
		SteamFrameController_LeftGyro_Yaw = 641,
		SteamFrameController_LeftGyro_Roll = 642,
		SteamFrameController_RightGyro_Move = 643,
		SteamFrameController_RightGyro_Pitch = 644,
		SteamFrameController_RightGyro_Yaw = 645,
		SteamFrameController_RightGyro_Roll = 646,
		SteamFrameController_LeftGrip_Pull = 647,
		SteamFrameController_LeftGrip_Click = 648,
		SteamFrameController_LeftGrip_Touch = 649,
		SteamFrameController_RightGrip_Pull = 650,
		SteamFrameController_RightGrip_Click = 651,
		SteamFrameController_RightGrip_Touch = 652,
		SteamFrameController_LeftThumbrest_Touch = 653,
		SteamFrameController_RightThumbrest_Touch = 654,
		SteamFrameController_Reserved1 = 655,
		SteamFrameController_Reserved2 = 656,
		SteamFrameController_Reserved3 = 657,
		SteamFrameController_Reserved4 = 658,
		SteamFrameController_Reserved5 = 659,
		SteamFrameController_Reserved6 = 660,
		SteamFrameController_Reserved7 = 661,
		SteamFrameController_Reserved8 = 662,
		SteamFrameController_Reserved9 = 663,
		SteamFrameController_Reserved10 = 664,
		SteamFrameController_Reserved11 = 665,
		SteamFrameController_Reserved12 = 666,
		SteamFrameController_Reserved13 = 667,
		SteamFrameController_Reserved14 = 668,
		SteamFrameController_Reserved15 = 669,
		SteamFrameController_Reserved16 = 670,
		SteamFrameController_Reserved17 = 671,
		SteamFrameController_Reserved18 = 672,
		SteamFrameController_Reserved19 = 673,
		SteamFrameController_Reserved20 = 674,
		Count = 675,
		MaximumPossibleValue = 32767,
	}
	
	//
	// ESteamControllerLEDFlag
	//
	internal enum SteamControllerLEDFlag : int
	{
		SetColor = 0,
		RestoreUserDefault = 1,
	}
	
	//
	// EUGCMatchingUGCType
	//
	public enum UgcType : int
	{
		Items = 0,
		Items_Mtx = 1,
		Items_ReadyToUse = 2,
		Collections = 3,
		Artwork = 4,
		Videos = 5,
		Screenshots = 6,
		AllGuides = 7,
		WebGuides = 8,
		IntegratedGuides = 9,
		UsableInGame = 10,
		ControllerBindings = 11,
		GameManagedItems = 12,
		All = -1,
	}
	
	//
	// EUserUGCList
	//
	internal enum UserUGCList : int
	{
		Published = 0,
		VotedOn = 1,
		VotedUp = 2,
		VotedDown = 3,
		WillVoteLater = 4,
		Favorited = 5,
		Subscribed = 6,
		UsedOrPlayed = 7,
		Followed = 8,
	}
	
	//
	// EUserUGCListSortOrder
	//
	internal enum UserUGCListSortOrder : int
	{
		CreationOrderDesc = 0,
		CreationOrderAsc = 1,
		TitleAsc = 2,
		LastUpdatedDesc = 3,
		SubscriptionDateDesc = 4,
		VoteScoreDesc = 5,
		ForModeration = 6,
	}
	
	//
	// EUGCQuery
	//
	internal enum UGCQuery : int
	{
		RankedByVote = 0,
		RankedByPublicationDate = 1,
		AcceptedForGameRankedByAcceptanceDate = 2,
		RankedByTrend = 3,
		FavoritedByFriendsRankedByPublicationDate = 4,
		CreatedByFriendsRankedByPublicationDate = 5,
		RankedByNumTimesReported = 6,
		CreatedByFollowedUsersRankedByPublicationDate = 7,
		NotYetRated = 8,
		RankedByTotalVotesAsc = 9,
		RankedByVotesUp = 10,
		RankedByTextSearch = 11,
		RankedByTotalUniqueSubscriptions = 12,
		RankedByPlaytimeTrend = 13,
		RankedByTotalPlaytime = 14,
		RankedByAveragePlaytimeTrend = 15,
		RankedByLifetimeAveragePlaytime = 16,
		RankedByPlaytimeSessionsTrend = 17,
		RankedByLifetimePlaytimeSessions = 18,
		RankedByLastUpdatedDate = 19,
		RankedByNumParentItems = 20,
		RankedByNumParentCollections = 21,
	}
	
	//
	// EItemUpdateStatus
	//
	internal enum ItemUpdateStatus : int
	{
		Invalid = 0,
		PreparingConfig = 1,
		PreparingContent = 2,
		UploadingContent = 3,
		UploadingPreviewFile = 4,
		CommittingChanges = 5,
	}
	
	//
	// EItemState
	//
	internal enum ItemState : int
	{
		None = 0,
		Subscribed = 1,
		LegacyItem = 2,
		Installed = 4,
		NeedsUpdate = 8,
		Downloading = 16,
		DownloadPending = 32,
		DisabledLocally = 64,
	}
	
	//
	// EItemStatistic
	//
	internal enum ItemStatistic : int
	{
		NumSubscriptions = 0,
		NumFavorites = 1,
		NumFollowers = 2,
		NumUniqueSubscriptions = 3,
		NumUniqueFavorites = 4,
		NumUniqueFollowers = 5,
		NumUniqueWebsiteViews = 6,
		ReportScore = 7,
		NumSecondsPlayed = 8,
		NumPlaytimeSessions = 9,
		NumComments = 10,
		NumSecondsPlayedDuringTimePeriod = 11,
		NumPlaytimeSessionsDuringTimePeriod = 12,
	}
	
	//
	// EItemPreviewType
	//
	public enum ItemPreviewType : int
	{
		Image = 0,
		YouTubeVideo = 1,
		Sketchfab = 2,
		EnvironmentMap_HorizontalCross = 3,
		EnvironmentMap_LatLong = 4,
		Clip = 5,
		ReservedMax = 255,
	}
	
	//
	// EUGCContentDescriptorID
	//
	internal enum UGCContentDescriptorID : int
	{
		NudityOrSexualContent = 1,
		FrequentViolenceOrGore = 2,
		AdultOnlySexualContent = 3,
		GratuitousSexualContent = 4,
		AnyMatureContent = 5,
	}
	
	//
	// ESteamItemFlags
	//
	internal enum SteamItemFlags : int
	{
		NoTrade = 1,
		Removed = 256,
		Consumed = 512,
	}
	
	//
	// ETimelineGameMode
	//
	public enum TimelineGameMode : int
	{
		Invalid = 0,
		Playing = 1,
		Staging = 2,
		Menus = 3,
		LoadingScreen = 4,
		Max = 5,
	}
	
	//
	// ETimelineEventClipPriority
	//
	public enum TimelineEventClipPriority : int
	{
		Invalid = 0,
		None = 1,
		Standard = 2,
		Featured = 3,
	}
	
	//
	// EParentalFeature
	//
	public enum ParentalFeature : int
	{
		Invalid = 0,
		Store = 1,
		Community = 2,
		Profile = 3,
		Friends = 4,
		News = 5,
		Trading = 6,
		Settings = 7,
		Console = 8,
		Browser = 9,
		ParentalSetup = 10,
		Library = 11,
		Test = 12,
		SiteLicense = 13,
		KioskMode_Deprecated = 14,
		BlockAlways = 15,
		Desktop = 16,
		Max = 17,
	}
	
	//
	// ESteamDeviceFormFactor
	//
	public enum SteamDeviceFormFactor : int
	{
		Unknown = 0,
		Phone = 1,
		Tablet = 2,
		Computer = 3,
		TV = 4,
		VRHeadset = 5,
	}
	
	//
	// ERemotePlayInputType
	//
	internal enum RemotePlayInputType : int
	{
		Unknown = 0,
		MouseMotion = 1,
		MouseButtonDown = 2,
		MouseButtonUp = 3,
		MouseWheel = 4,
		KeyDown = 5,
		KeyUp = 6,
	}
	
	//
	// ERemotePlayMouseButton
	//
	internal enum RemotePlayMouseButton : int
	{
		Left = 1,
		Right = 2,
		Middle = 16,
		X1 = 32,
		X2 = 64,
	}
	
	//
	// ERemotePlayMouseWheelDirection
	//
	internal enum RemotePlayMouseWheelDirection : int
	{
		Up = 1,
		Down = 2,
		Left = 3,
		Right = 4,
	}
	
	//
	// ERemotePlayScancode
	//
	internal enum RemotePlayScancode : int
	{
		Unknown = 0,
		A = 4,
		B = 5,
		C = 6,
		D = 7,
		E = 8,
		F = 9,
		G = 10,
		H = 11,
		I = 12,
		J = 13,
		K = 14,
		L = 15,
		M = 16,
		N = 17,
		O = 18,
		P = 19,
		Q = 20,
		R = 21,
		S = 22,
		T = 23,
		U = 24,
		V = 25,
		W = 26,
		X = 27,
		Y = 28,
		Z = 29,
		RemotePlayScancode1 = 30,
		RemotePlayScancode2 = 31,
		RemotePlayScancode3 = 32,
		RemotePlayScancode4 = 33,
		RemotePlayScancode5 = 34,
		RemotePlayScancode6 = 35,
		RemotePlayScancode7 = 36,
		RemotePlayScancode8 = 37,
		RemotePlayScancode9 = 38,
		RemotePlayScancode0 = 39,
		Return = 40,
		Escape = 41,
		Backspace = 42,
		Tab = 43,
		Space = 44,
		Minus = 45,
		Equals = 46,
		LeftBracket = 47,
		RightBracket = 48,
		Backslash = 49,
		Semicolon = 51,
		Apostrophe = 52,
		Grave = 53,
		Comma = 54,
		Period = 55,
		Slash = 56,
		CapsLock = 57,
		F1 = 58,
		F2 = 59,
		F3 = 60,
		F4 = 61,
		F5 = 62,
		F6 = 63,
		F7 = 64,
		F8 = 65,
		F9 = 66,
		F10 = 67,
		F11 = 68,
		F12 = 69,
		Insert = 73,
		Home = 74,
		PageUp = 75,
		Delete = 76,
		End = 77,
		PageDown = 78,
		Right = 79,
		Left = 80,
		Down = 81,
		Up = 82,
		KeypadDivide = 84,
		KeypadMultiply = 85,
		KeypadMinus = 86,
		KeypadPlus = 87,
		KeypadEnter = 88,
		Keypad1 = 89,
		Keypad2 = 90,
		Keypad3 = 91,
		Keypad4 = 92,
		Keypad5 = 93,
		Keypad6 = 94,
		Keypad7 = 95,
		Keypad8 = 96,
		Keypad9 = 97,
		Keypad0 = 98,
		KeypadPeriod = 99,
		LeftControl = 224,
		LeftShift = 225,
		LeftAlt = 226,
		LeftGUI = 227,
		RightControl = 228,
		RightShift = 229,
		RightALT = 230,
		RightGUI = 231,
	}
	
	//
	// ERemotePlayKeyModifier
	//
	internal enum RemotePlayKeyModifier : int
	{
		None = 0,
		LeftShift = 1,
		RightShift = 2,
		LeftControl = 64,
		RightControl = 128,
		LeftAlt = 256,
		RightAlt = 512,
		LeftGUI = 1024,
		RightGUI = 2048,
		NumLock = 4096,
		CapsLock = 8192,
		Mask = 65535,
	}
	
	//
	// ESteamNetworkingAvailability
	//
	public enum SteamNetworkingAvailability : int
	{
		CannotTry = -102,
		Failed = -101,
		Previously = -100,
		Retrying = -10,
		NeverTried = 1,
		Waiting = 2,
		Attempting = 3,
		Current = 100,
		Unknown = 0,
		Force32bit = 2147483647,
	}
	
	//
	// ESteamNetworkingIdentityType
	//
	internal enum NetIdentityType : int
	{
		Invalid = 0,
		SteamID = 16,
		XboxPairwiseID = 17,
		SonyPSN = 18,
		IPAddress = 1,
		GenericString = 2,
		GenericBytes = 3,
		UnknownType = 4,
		Force32bit = 2147483647,
	}
	
	//
	// ESteamNetworkingFakeIPType
	//
	internal enum SteamNetworkingFakeIPType : int
	{
		Invalid = 0,
		NotFake = 1,
		GlobalIPv4 = 2,
		LocalIPv4 = 3,
	}
	
	//
	// ESteamNetworkingConnectionState
	//
	public enum ConnectionState : int
	{
		None = 0,
		Connecting = 1,
		FindingRoute = 2,
		Connected = 3,
		ClosedByPeer = 4,
		ProblemDetectedLocally = 5,
		FinWait = -1,
		Linger = -2,
		Dead = -3,
	}
	
	//
	// ESteamNetConnectionEnd
	//
	public enum NetConnectionEnd : int
	{
		Invalid = 0,
		App_Min = 1000,
		App_Generic = 1000,
		App_Max = 1999,
		AppException_Min = 2000,
		AppException_Generic = 2000,
		AppException_Max = 2999,
		Local_Min = 3000,
		Local_OfflineMode = 3001,
		Local_ManyRelayConnectivity = 3002,
		Local_HostedServerPrimaryRelay = 3003,
		Local_NetworkConfig = 3004,
		Local_Rights = 3005,
		Local_P2P_ICE_NoPublicAddresses = 3006,
		Local_Max = 3999,
		Remote_Min = 4000,
		Remote_Timeout = 4001,
		Remote_BadCrypt = 4002,
		Remote_BadCert = 4003,
		Remote_BadProtocolVersion = 4006,
		Remote_P2P_ICE_NoPublicAddresses = 4007,
		Remote_Max = 4999,
		Misc_Min = 5000,
		Misc_Generic = 5001,
		Misc_InternalError = 5002,
		Misc_Timeout = 5003,
		Misc_SteamConnectivity = 5005,
		Misc_NoRelaySessionsToClient = 5006,
		Misc_P2P_Rendezvous = 5008,
		Misc_P2P_NAT_Firewall = 5009,
		Misc_PeerSentNoConnection = 5010,
		Misc_Max = 5999,
	}
	
	//
	// ESteamNetworkingConfigScope
	//
	internal enum NetConfigScope : int
	{
		Global = 1,
		SocketsInterface = 2,
		ListenSocket = 3,
		Connection = 4,
	}
	
	//
	// ESteamNetworkingConfigDataType
	//
	internal enum NetConfigType : int
	{
		Int32 = 1,
		Int64 = 2,
		Float = 3,
		String = 4,
		Ptr = 5,
	}
	
	//
	// ESteamNetworkingConfigValue
	//
	internal enum NetConfig : int
	{
		Invalid = 0,
		TimeoutInitial = 24,
		TimeoutConnected = 25,
		SendBufferSize = 9,
		RecvBufferSize = 47,
		RecvBufferMessages = 48,
		RecvMaxMessageSize = 49,
		RecvMaxSegmentsPerPacket = 50,
		ConnectionUserData = 40,
		SendRateMin = 10,
		SendRateMax = 11,
		NagleTime = 12,
		IP_AllowWithoutAuth = 23,
		IPLocalHost_AllowWithoutAuth = 52,
		MTU_PacketSize = 32,
		MTU_DataSize = 33,
		Unencrypted = 34,
		SymmetricConnect = 37,
		LocalVirtualPort = 38,
		DualWifi_Enable = 39,
		EnableDiagnosticsUI = 46,
		SendTimeSincePreviousPacket = 59,
		FakePacketLoss_Send = 2,
		FakePacketLoss_Recv = 3,
		FakePacketLag_Send = 4,
		FakePacketLag_Recv = 5,
		FakePacketJitter_Send_Avg = 53,
		FakePacketJitter_Send_Max = 54,
		FakePacketJitter_Send_Pct = 55,
		FakePacketJitter_Recv_Avg = 56,
		FakePacketJitter_Recv_Max = 57,
		FakePacketJitter_Recv_Pct = 58,
		FakePacketReorder_Send = 6,
		FakePacketReorder_Recv = 7,
		FakePacketReorder_Time = 8,
		FakePacketDup_Send = 26,
		FakePacketDup_Recv = 27,
		FakePacketDup_TimeMax = 28,
		PacketTraceMaxBytes = 41,
		FakeRateLimit_Send_Rate = 42,
		FakeRateLimit_Send_Burst = 43,
		FakeRateLimit_Recv_Rate = 44,
		FakeRateLimit_Recv_Burst = 45,
		OutOfOrderCorrectionWindowMicroseconds = 51,
		Callback_ConnectionStatusChanged = 201,
		Callback_AuthStatusChanged = 202,
		Callback_RelayNetworkStatusChanged = 203,
		Callback_MessagesSessionRequest = 204,
		Callback_MessagesSessionFailed = 205,
		Callback_CreateConnectionSignaling = 206,
		Callback_FakeIPResult = 207,
		P2P_STUN_ServerList = 103,
		P2P_Transport_ICE_Enable = 104,
		P2P_Transport_ICE_Penalty = 105,
		P2P_Transport_SDR_Penalty = 106,
		P2P_TURN_ServerList = 107,
		P2P_TURN_UserList = 108,
		P2P_TURN_PassList = 109,
		P2P_Transport_ICE_Implementation = 110,
		SDRClient_ConsecutitivePingTimeoutsFailInitial = 19,
		SDRClient_ConsecutitivePingTimeoutsFail = 20,
		SDRClient_MinPingsBeforePingAccurate = 21,
		SDRClient_SingleSocket = 22,
		SDRClient_ForceRelayCluster = 29,
		SDRClient_DevTicket = 30,
		SDRClient_ForceProxyAddr = 31,
		SDRClient_FakeClusterPing = 36,
		SDRClient_LimitPingProbesToNearestN = 60,
		LogLevel_AckRTT = 13,
		LogLevel_PacketDecode = 14,
		LogLevel_Message = 15,
		LogLevel_PacketGaps = 16,
		LogLevel_P2PRendezvous = 17,
		LogLevel_SDRRelayPings = 18,
		ECN = 999,
		SDRClient_EnableTOSProbes = 998,
		DELETED_EnumerateDevVars = 35,
	}
	
	//
	// ESteamNetworkingGetConfigValueResult
	//
	internal enum NetConfigResult : int
	{
		BadValue = -1,
		BadScopeObj = -2,
		BufferTooSmall = -3,
		OK = 1,
		OKInherited = 2,
	}
	
	//
	// ESteamNetworkingSocketsDebugOutputType
	//
	public enum NetDebugOutput : int
	{
		None = 0,
		Bug = 1,
		Error = 2,
		Important = 3,
		Warning = 4,
		Msg = 5,
		Verbose = 6,
		Debug = 7,
		Everything = 8,
	}
	
	//
	// ESteamAPIInitResult
	//
	internal enum SteamAPIInitResult : int
	{
		OK = 0,
		FailedGeneric = 1,
		NoSteamClient = 2,
		VersionMismatch = 3,
	}
	
	//
	// EServerMode
	//
	internal enum ServerMode : int
	{
		Invalid = 0,
		NoAuthentication = 1,
		Authentication = 2,
		AuthenticationAndSecure = 3,
	}
	
}
