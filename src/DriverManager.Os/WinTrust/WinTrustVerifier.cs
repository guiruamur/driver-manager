using System.Runtime.InteropServices;
using DriverManager.Core.Models;
using DriverManager.Core.Services;

namespace DriverManager.Os.WinTrust;

public sealed class WinTrustVerifier : ISignatureVerifier
{
    public SignatureStatus Verify(string filePath)
    {
        if (!File.Exists(filePath)) return SignatureStatus.Unknown;

        var fileInfo = new WinTrustNative.WINTRUST_FILE_INFO
        {
            cbStruct = (uint)Marshal.SizeOf<WinTrustNative.WINTRUST_FILE_INFO>(),
            pcwszFilePath = filePath,
            hFile = IntPtr.Zero,
            pgKnownSubject = IntPtr.Zero
        };

        var fileInfoPtr = Marshal.AllocHGlobal(Marshal.SizeOf(fileInfo));
        try
        {
            Marshal.StructureToPtr(fileInfo, fileInfoPtr, fDeleteOld: false);

            var data = new WinTrustNative.WINTRUST_DATA
            {
                cbStruct = (uint)Marshal.SizeOf<WinTrustNative.WINTRUST_DATA>(),
                pPolicyCallbackData = IntPtr.Zero,
                pSIPClientData = IntPtr.Zero,
                dwUIChoice = WinTrustNative.WTD_UI_NONE,
                fdwRevocationChecks = WinTrustNative.WTD_REVOKE_NONE,
                dwUnionChoice = WinTrustNative.WTD_CHOICE_FILE,
                pFile = fileInfoPtr,
                dwStateAction = WinTrustNative.WTD_STATEACTION_VERIFY,
                hWVTStateData = IntPtr.Zero,
                pwszURLReference = null,
                dwProvFlags = 0,
                dwUIContext = 0,
                pSignatureSettings = IntPtr.Zero
            };

            var actionId = WinTrustNative.WINTRUST_ACTION_GENERIC_VERIFY_V2;
            var hr = WinTrustNative.WinVerifyTrust(IntPtr.Zero, ref actionId, ref data);

            // Cleanup
            data.dwStateAction = WinTrustNative.WTD_STATEACTION_CLOSE;
            WinTrustNative.WinVerifyTrust(IntPtr.Zero, ref actionId, ref data);

            return hr switch
            {
                0 => SignatureStatus.Signed,
                unchecked((int)0x800B0100) => SignatureStatus.Unsigned, // TRUST_E_NOSIGNATURE
                unchecked((int)0x800B0101) => SignatureStatus.Invalid,  // CERT_E_EXPIRED
                _ => SignatureStatus.Invalid
            };
        }
        finally
        {
            Marshal.FreeHGlobal(fileInfoPtr);
        }
    }
}
