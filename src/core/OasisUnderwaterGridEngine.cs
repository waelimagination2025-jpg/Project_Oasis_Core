// احفظ الملف بدقة باسم: src/core/OasisUnderwaterGridEngine.cs
using System;
using System.Collections.Concurrent;
using Godot;

namespace Oasis.Core.Simulation
{
    public enum WaterDensityTier { Shallows, Twilight_Zone, Midnight_Abyss }
    
    public struct UnderwaterNode
    {
        public string ResourceId { get; set; }
        public int MarineFaunaCount { get; set; }
        public bool HasAbyssalCurrents { get; set; }
        public WaterDensityTier Density { get; set; }
    }

    public sealed class OasisUnderwaterGridEngine
    {
        // استخدام مصفوفة ثلاثية الأبعاد هيدروليكية لتمثيل حجم البيئة المائية (32x32x16 Layer Grid)
        private readonly UnderwaterNode[,,] _underwaterVolumetricMatrix = new UnderwaterNode[32, 32, 16];
        private readonly ConcurrentDictionary<string, Vector3> _marineLifeTracker = new ConcurrentDictionary<string, Vector3>();
        private readonly float _gravityConstant = 9.8f;

        public OasisUnderwaterGridEngine()
        {
            InitializeProceduralAbyss();
        }

        private void InitializeProceduralAbyss()
        {
            for (int x = 0; x < 32; x++)
            {
                for (int y = 0; y < 32; y++)
                {
                    for (int z = 0; z < 16; z++)
                    {
                        // فرز طبقات الكثافة والضغط المائي تلقائياً بناءً على العمق (Z-Axis)
                        WaterDensityTier tier = z switch
                        {
                            < 4 => WaterDensityTier.Shallows,
                            < 10 => WaterDensityTier.Twilight_Zone,
                            _ => WaterDensityTier.Midnight_Abyss
                        };

                        _underwaterVolumetricMatrix[x, y, z] = new UnderwaterNode
                        {
                            ResourceId = z > 12 ? "Abyssal_Pearl" : "Coral_Fragment",
                            MarineFaunaCount = new Random().Next(0, 5),
                            HasAbyssalCurrents = z > 8,
                            Density = tier
                        };
                    }
                }
            }
            Console.WriteLine("[UNDERWATER ENGINE] 🌊 تم بناء مصفوفة البيئة المائية العميقة وتوليد خنادق العُمق الإجرائية.");
        }

        /// <summary>
        /// حساب قوة الطفو والمقاومة المائية (Calculate Buoyancy Force Vector):
        /// حساب قوى التوازن والفيزياء الهيدروليكية لمنع حدوث لاغ أو انقطاع في الإطارات أثناء الغوص والسباحة
        /// </summary>
        public Vector3 CalculateBuoyancyForce(Vector3 objectPosition, float objectMass, float objectVolume)
        {
            // مطابقة إحداثيات الكائن في العالم مع أبعاد مصفوفة الـ Grid ثلاثية الأبعاد
            int gridX = Math.Clamp((int)objectPosition.X, 0, 31);
            int gridY = Math.Clamp((int)objectPosition.Y, 0, 31);
            int gridZ = Math.Clamp((int)objectPosition.Z, 0, 15);

            UnderwaterNode currentNode = _underwaterVolumetricMatrix[gridX, gridY, gridZ];

            // تحديد معامل كثافة السائل بناءً على عمق الخندق الحالي
            float fluidDensity = currentNode.Density switch
            {
                WaterDensityTier.Shallows => 1.0f,
                WaterDensityTier.Twilight_Zone => 1.25f,
                WaterDensityTier.Midnight_Abyss => 1.6f,
                _ => 1.0f
            };

            // معادلة أرخميدس للطفو: القوة = الكثافة * الحجم المزاح * الجاذبية
            float buoyancyMagnitude = fluidDensity * objectVolume * _gravityConstant;
            
            // حساب قوة المقاومة الهيدروليكية (Drag Force) لمقاومة الحركة لأسفل
            Vector3 upwardForce = Vector3.Up * buoyancyMagnitude;

            // إذا كانت المنطقة تحتوي على تيارات مائية جارفة (Abyssal Currents) يتم حقن متجهات انحراف جانبية
            if (currentNode.HasAbyssalCurrents)
            {
                upwardForce += new Vector3(0.3f, 0.0f, 0.1f) * fluidDensity;
            }

            return upwardForce;
        }

        public UnderwaterNode GetNodeData(int x, int y, int z)
        {
            return _underwaterVolumetricMatrix[Math.Clamp(x, 0, 31), Math.Clamp(y, 0, 31), Math.Clamp(z, 0, 15)];
        }
    }
}
