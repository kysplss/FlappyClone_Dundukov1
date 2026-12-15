using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Events;
using System.IO;
public static class ProjectSetup {
    static Sprite birdSprite, pipeSprite, groundSprite, cloudSprite;
    static Color C(string hex) { ColorUtility.TryParseHtmlString("#"+hex,out var c); return c; }
    static Sprite Load(string name) { var path="Assets/Sprites/"+name+".png"; foreach(var asset in AssetDatabase.LoadAllAssetsAtPath(path)) if(asset is Sprite sprite) return sprite; throw new System.InvalidOperationException("Sprite not imported: "+path); }
    [InitializeOnLoadMethod] static void Auto() { EditorApplication.delayCall += () => { if (!File.Exists("Assets/Scenes/Flappy.unity") && !EditorApplication.isPlayingOrWillChangePlaymode) Generate(); }; }
    static GameObject Art(string name, Sprite sprite, Vector2 pos, Vector2 size, int order, Transform parent=null) {
        var g=new GameObject(name); if(parent) g.transform.SetParent(parent,false); g.transform.localPosition=pos;
        var r=g.AddComponent<SpriteRenderer>(); r.sprite=sprite; r.sortingOrder=order;
        g.transform.localScale=new Vector3(size.x/sprite.bounds.size.x,size.y/sprite.bounds.size.y,1); return g;
    }
    static void Box(GameObject g) { var b=g.AddComponent<BoxCollider2D>(); b.size=g.GetComponent<SpriteRenderer>().sprite.bounds.size; }
    static RectTransform Rect(string name, Transform parent, Vector2 anchor, Vector2 size, Vector2 pos) {
        var g=new GameObject(name,typeof(RectTransform)); var r=g.GetComponent<RectTransform>(); r.SetParent(parent,false); r.anchorMin=r.anchorMax=anchor; r.sizeDelta=size; r.anchoredPosition=pos; return r;
    }
    static Text Label(string name,Transform parent,Vector2 anchor,Vector2 size,Vector2 pos,string value,int fontSize,Color color) {
        var r=Rect(name,parent,anchor,size,pos); var t=r.gameObject.AddComponent<Text>(); t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); t.text=value; t.fontSize=fontSize; t.fontStyle=FontStyle.Bold; t.alignment=TextAnchor.MiddleCenter; t.color=color; t.raycastTarget=false; return t;
    }
    [MenuItem("Flappy Clone/Generate scene")]
    public static void Generate() {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        Directory.CreateDirectory("Assets/Scenes"); Directory.CreateDirectory("Assets/Prefabs"); AssetDatabase.Refresh();
        foreach(var name in new[]{"bird","pipe","ground","cloud"}) {
            var path="Assets/Sprites/"+name+".png"; var imp=(TextureImporter)AssetImporter.GetAtPath(path); if(imp==null) throw new System.InvalidOperationException("Missing texture: "+path); imp.textureType=TextureImporterType.Sprite; imp.spriteImportMode=SpriteImportMode.Single; imp.spritePixelsPerUnit=100; imp.SaveAndReimport();
        }
        birdSprite=Load("bird"); pipeSprite=Load("pipe"); groundSprite=Load("ground"); cloudSprite=Load("cloud");
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var cam=new GameObject("Main Camera").AddComponent<Camera>(); cam.tag="MainCamera"; cam.orthographic=true; cam.orthographicSize=6; cam.transform.position=new Vector3(0,0,-10); cam.backgroundColor=C("78CDE8"); cam.clearFlags=CameraClearFlags.SolidColor;
        for(int i=0;i<2;i++) { var cloud=Art("Clouds",cloudSprite,new Vector2(i*8,2.4f),new Vector2(8,5),-5); var par=cloud.AddComponent<Parallax>(); par.width=8; }
        for(int i=0;i<2;i++) { var ground=Art("Ground visual",groundSprite,new Vector2(i*8,-5.5f),new Vector2(8,1),3); var par=ground.AddComponent<Parallax>(); par.speed=3; par.width=8; }
        foreach(float y in new[]{-5.5f,6.4f}) { var wall=new GameObject("Boundary"); wall.transform.position=new Vector2(0,y); wall.AddComponent<BoxCollider2D>().size=new Vector2(30,1); }
        var bird=Art("Bird",birdSprite,new Vector2(-1.3f,0),new Vector2(.76f,.76f),2); bird.tag="Player"; var rb=bird.AddComponent<Rigidbody2D>(); rb.gravityScale=2.5f; rb.collisionDetectionMode=CollisionDetectionMode2D.Continuous; rb.constraints=RigidbodyConstraints2D.FreezeRotation; rb.interpolation=RigidbodyInterpolation2D.Interpolate; bird.AddComponent<CircleCollider2D>().radius=.26f; var bc=bird.AddComponent<BirdController>();
        var root=new GameObject("Pipe"); var prb=root.AddComponent<Rigidbody2D>(); prb.bodyType=RigidbodyType2D.Kinematic; prb.interpolation=RigidbodyInterpolation2D.Interpolate; var pipe=root.AddComponent<Pipe>();
        var bottom=Art("PipeBottom",pipeSprite,new Vector2(0,-5.4f),new Vector2(1.15f,8),0,root.transform); Box(bottom);
        var top=Art("PipeTop",pipeSprite,new Vector2(0,5.4f),new Vector2(1.15f,8),0,root.transform); top.transform.localRotation=Quaternion.Euler(0,0,180); Box(top);
        var zone=new GameObject("ScoreZone"); zone.transform.SetParent(root.transform,false); zone.transform.localPosition=new Vector2(.65f,0); var trigger=zone.AddComponent<BoxCollider2D>(); trigger.size=new Vector2(.12f,2.8f); trigger.isTrigger=true;
        var prefab=PrefabUtility.SaveAsPrefabAsset(root,"Assets/Prefabs/Pipe.prefab"); Object.DestroyImmediate(root);
        var spawner=new GameObject("PipeSpawner").AddComponent<PipeSpawner>(); spawner.pipePrefab=prefab.GetComponent<Pipe>();
        var gm=new GameObject("GameManager").AddComponent<GameManager>(); gm.bird=bc;
        var canvas=new GameObject("Canvas",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster)); canvas.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay; var scaler=canvas.GetComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution=new Vector2(1080,1920); scaler.matchWidthOrHeight=.5f;
        new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));
        gm.scoreText=Label("Score",canvas.transform,new Vector2(.5f,.88f),new Vector2(600,180),Vector2.zero,"0",120,Color.white); var outline=gm.scoreText.gameObject.AddComponent<Outline>(); outline.effectColor=C("24485A"); outline.effectDistance=new Vector2(4,-4);
        gm.hint=Label("Hint",canvas.transform,new Vector2(.5f,.16f),new Vector2(900,100),Vector2.zero,"TAP TO FLY",46,C("24485A"));
        var panel=Rect("GameOver",canvas.transform,new Vector2(.5f,.5f),new Vector2(900,780),Vector2.zero); panel.gameObject.AddComponent<Image>().color=C("183C50"); gm.gameOverPanel=panel.gameObject;
        Label("Title",panel,new Vector2(.5f,.8f),new Vector2(850,150),Vector2.zero,"GAME OVER",90,C("FFE48A"));
        gm.resultText=Label("Result",panel,new Vector2(.5f,.52f),new Vector2(800,230),Vector2.zero,"",64,Color.white);
        var button=Rect("Restart",panel,new Vector2(.5f,.19f),new Vector2(680,140),Vector2.zero); button.gameObject.AddComponent<Image>().color=C("F6CB52"); var b=button.gameObject.AddComponent<Button>(); UnityEventTools.AddPersistentListener(b.onClick,gm.RestartGame); Label("Button text",button,new Vector2(.5f,.5f),new Vector2(650,130),Vector2.zero,"PLAY AGAIN",56,C("183C50")); panel.gameObject.SetActive(false);
        PlayerSettings.productName="FlappyClone_Dundukov"; PlayerSettings.companyName="Dundukov Nikita"; PlayerSettings.defaultInterfaceOrientation=UIOrientation.Portrait; PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android,"com.dundukov.flappyclone");
        EditorSceneManager.SaveScene(scene,"Assets/Scenes/Flappy.unity"); EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Scenes/Flappy.unity",true)}; AssetDatabase.SaveAssets();
    }
    [MenuItem("Flappy Clone/Build Android APK")]
    public static void BuildAndroid() {
        if (!File.Exists("Assets/Scenes/Flappy.unity")) Generate();
        Directory.CreateDirectory("Builds"); EditorUserBuildSettings.buildAppBundle=false;
        var report=BuildPipeline.BuildPlayer(new[]{"Assets/Scenes/Flappy.unity"},"Builds/FlappyClone_Dundukov.apk",BuildTarget.Android,BuildOptions.None);
        if(report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded) throw new System.Exception("Android build failed: "+report.summary.result);
    }
}
