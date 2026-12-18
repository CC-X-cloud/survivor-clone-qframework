using QFramework;

namespace WebProject
{
    public class WebGL : Architecture<WebGL>
    {
        protected override void Init()
        {
            ResKit.Init();

            RegisterModel(new PlayerModel());
            RegisterSystem(new EquipmentSystem());
        }
    }
}
