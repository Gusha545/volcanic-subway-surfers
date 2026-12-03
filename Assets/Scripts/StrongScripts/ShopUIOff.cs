using UnityEngine;

public class ShopUIOff : MonoBehaviour
{
    void Update()
    {
        // 查找名为"_UIDrawCall [GenericAtlas]"的游戏对象
        GameObject targetObject = GameObject.Find("_UIDrawCall [GenericAtlas]");

        // 如果找到了匹配的对象并且它有Mesh Renderer组件
        if (targetObject != null && targetObject.GetComponent<MeshRenderer>() != null)
        {
            MeshRenderer meshRenderer = targetObject.GetComponent<MeshRenderer>();

            // 关闭Mesh Renderer
            meshRenderer.enabled = false;
        }
    }
}