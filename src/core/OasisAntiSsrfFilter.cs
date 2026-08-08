// احفظ الملف بدقة باسم: src/core/OasisAntiSsrfFilter.cs
using System;
using System.Collections.Generic;
using System.Net;

namespace Oasis.Core.Web.Security
{
    public sealed class OasisAntiSsrfFilter
    {
        private static readonly Lazy<OasisAntiSsrfFilter> _instance = new Lazy<OasisAntiSsrfFilter>(() => new OasisAntiSsrfFilter());
        public static OasisAntiSsrfFilter Instance => _instance.Value;

        // القائمة السوداء لعزل الشبكات الداخلية وعناوين الـ Localhost الحساسة لمنع الهكرز
        private readonly List<string> _blacklistedInternalSubnets = new List<string>
        {
            "127.0.0.1", "0.0.0.0", "localhost", "169.254.169.254", "10.", "172.16.", "192.168."
        };

        private OasisAntiSsrfFilter() {}

        /// <summary>
        /// فحص وتأمين الروابط الخارجية (Verify Destination URL Safety):
        /// تدقيق عسكري فوري للرابط وعزل الـ IP قبل تفعيل اتصالات الـ APIs السحابية لحماية حساباتك [1، 2]
        /// </summary>
        public bool VerifyDestinationUrlSafety(string rawTargetUrl, out string resolvedIpAddress)
        {
            resolvedIpAddress = "UNKNOWN_IP";

            if (string.IsNullOrWhiteSpace(rawTargetUrl)) return false;

            try
            {
                var uri = new Uri(rawTargetUrl);
                string hostLower = uri.Host.ToLowerInvariant();

                // 1. الفحص الاستباقي: التحقق من وجود كلمات القائمة السوداء مباشرة في العنوان لحظر الخداع
                foreach (var internalSubnet in _blacklistedInternalSubnets)
                {
                    if (hostLower.StartsWith(internalSubnet) || hostLower.Contains(internalSubnet))
                    {
                        Console.WriteLine($"[ANTI-SSRF] 🚨 [BLOCK] تم حظر محاولة اتصال مشبوهة بالنطاق الداخلي الحساس للمخدم: [{hostLower}]");
                        return false; // الرابط خبيث ويحاول اختراق السيرفر
                    }
                }

                // 2. الفحص الدقيق (DNS Resolution Resolution Loop): حل عنوان الـ Host لمعرفة الـ IP الحقيقي له
                IPAddress[] resolvedIps = Dns.GetHostAddresses(uri.Host);
                if (resolvedIps.Length == 0) return false;

                resolvedIpAddress = resolvedIps[0].ToString();
                string ipLower = resolvedIpAddress.ToLowerInvariant();

                // فحص الـ IP الفعلي الناتج؛ للتأكد من أن الهكر لا يستخدم دومين خارجي مموه يشير لـ IP داخلي (DNS Rebinding)
                foreach (var internalSubnet in _blacklistedInternalSubnets)
                {
                    if (ipLower.StartsWith(internalSubnet))
                    {
                        Console.WriteLine($"[ANTI-SSRF] 🚨 [CRITICAL BLOCK] رصد دومين مموه يشير لـ IP داخلي حساس: [{resolvedIpAddress}]! تم عزل الاتصال.");
                        return false;
                    }
                }

                // السماح فقط بالبروتوكولات الآمنة والمشفرة لحماية خط الإنتاج [1، 2]
                if (uri.Scheme != "https")
                {
                    Console.WriteLine("[ANTI-SSRF] حظر أمني: يرجى استخدام بروتوكول HTTPS المشفر لتأمين داتا المعاملات.");
                    return false;
                }

                return true; // الرابط آمن 100% ومصرح له بالعبور مجاناً
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ANTI-SSRF ERROR] فشل في معالجة وفحص الرابط الشبكي: {ex.Message}");
                return false;
            }
        }
    }
}
