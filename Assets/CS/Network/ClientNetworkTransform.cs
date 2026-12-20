using Unity.Netcode.Components;

// احتياطي فقط: استخدمه بدل NetworkTransform على Player
// إذا لم تجد خيار Authority Mode = Owner في الـ Inspector.
public class ClientNetworkTransform : NetworkTransform
{
    protected override bool OnIsServerAuthoritative() => false;
}
