using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using System.Linq;

namespace BrowserMigrationTool.CLI.Services
{
    public class LicenseManager
    {
        private readonly string _licenseFile;
        private LicenseInfo _licenseInfo;

        public LicenseManager()
        {
            _licenseFile = Path.Combine(AppContext.BaseDirectory, "license.json");
            _licenseInfo = LoadLicense();
        }

        public LicenseType GetLicenseType()
        {
            if (_licenseInfo.IsPremium && _licenseInfo.ExpiryDate > DateTime.Now)
            {
                return LicenseType.Premium;
            }
            return LicenseType.Community;
        }

        public bool CanPerformMigration(out string reason)
        {
            reason = "";
            
            var licenseType = GetLicenseType();
            
            if (licenseType == LicenseType.Community)
            {
                // Community: Only default profile allowed
                if (_licenseInfo.MigrationsUsed >= 1)
                {
                    reason = "Community version allows 1 free migration of the default profile only.\n" +
                            "Upgrade to Premium for unlimited migrations of all profiles.";
                    return false;
                }
                return true;
            }
            
            // Premium: Check migration count
            if (_licenseInfo.MigrationsUsed >= _licenseInfo.MigrationsAllowed)
            {
                reason = $"Migration limit reached ({_licenseInfo.MigrationsAllowed} migrations used).\n" +
                        "Purchase additional migration pack or upgrade license.";
                return false;
            }
            
            return true;
        }

        public bool IsDefaultProfileOnly()
        {
            return GetLicenseType() == LicenseType.Community;
        }

        public void RecordMigration()
        {
            _licenseInfo.MigrationsUsed++;
            _licenseInfo.LastMigrationDate = DateTime.Now;
            SaveLicense();
        }

        public void ActivatePremiumLicense(string licenseKey, int migrations = 10)
        {
            // Simple license key validation (in production, use proper validation)
            if (IsValidLicenseKey(licenseKey))
            {
                _licenseInfo.IsPremium = true;
                _licenseInfo.LicenseKey = licenseKey;
                _licenseInfo.MigrationsAllowed += migrations;
                _licenseInfo.ExpiryDate = DateTime.Now.AddYears(1);
                _licenseInfo.ActivationDate = DateTime.Now;
                SaveLicense();
            }
        }

        public LicenseStatus GetLicenseStatus()
        {
            var licenseType = GetLicenseType();
            
            return new LicenseStatus
            {
                LicenseType = licenseType,
                MigrationsUsed = _licenseInfo.MigrationsUsed,
                MigrationsRemaining = licenseType == LicenseType.Community ? 
                    Math.Max(0, 1 - _licenseInfo.MigrationsUsed) : 
                    Math.Max(0, _licenseInfo.MigrationsAllowed - _licenseInfo.MigrationsUsed),
                ExpiryDate = _licenseInfo.ExpiryDate,
                IsExpired = _licenseInfo.IsPremium && _licenseInfo.ExpiryDate <= DateTime.Now
            };
        }

        private LicenseInfo LoadLicense()
        {
            try
            {
                if (File.Exists(_licenseFile))
                {
                    var json = File.ReadAllText(_licenseFile);
                    return JsonSerializer.Deserialize<LicenseInfo>(json) ?? CreateDefaultLicense();
                }
            }
            catch
            {
                // If license file is corrupted, create new one
            }
            
            return CreateDefaultLicense();
        }

        private LicenseInfo CreateDefaultLicense()
        {
            return new LicenseInfo
            {
                IsPremium = false,
                MigrationsUsed = 0,
                MigrationsAllowed = 1, // Community gets 1 free migration
                CreationDate = DateTime.Now,
                ExpiryDate = DateTime.MaxValue
            };
        }

        private void SaveLicense()
        {
            try
            {
                var json = JsonSerializer.Serialize(_licenseInfo, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_licenseFile, json);
            }
            catch
            {
                // Ignore save errors
            }
        }

        private bool IsValidLicenseKey(string licenseKey)
        {
            // Simple validation - in production, use proper license validation
            return !string.IsNullOrEmpty(licenseKey) && 
                   licenseKey.Length >= 16 && 
                   licenseKey.Contains("-");
        }
    }

    public class LicenseInfo
    {
        public bool IsPremium { get; set; }
        public string LicenseKey { get; set; } = "";
        public int MigrationsUsed { get; set; }
        public int MigrationsAllowed { get; set; }
        public DateTime CreationDate { get; set; }
        public DateTime ActivationDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public DateTime LastMigrationDate { get; set; }
    }

    public class LicenseStatus
    {
        public LicenseType LicenseType { get; set; }
        public int MigrationsUsed { get; set; }
        public int MigrationsRemaining { get; set; }
        public DateTime ExpiryDate { get; set; }
        public bool IsExpired { get; set; }
    }

    public enum LicenseType
    {
        Community,
        Premium
    }
}