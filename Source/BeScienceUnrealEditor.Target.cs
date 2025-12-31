// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;
using System.Collections.Generic;

public class BeScienceUnrealEditorTarget : TargetRules
{
    public BeScienceUnrealEditorTarget(TargetInfo Target) : base(Target)
    {
        Type = TargetType.Editor;

        // [중요 1] 런처 엔진에서는 Unique를 쓸 수 없으므로 Shared(기본값) 사용
        // BuildEnvironment = TargetBuildEnvironment.Unique; // 이 줄 삭제!

        // [중요 2] Shared 환경에서 충돌을 피하기 위해, 엔진과 똑같은 최신 설정을 사용
        DefaultBuildSettings = BuildSettingsVersion.Latest; // V5 -> Latest (V6) 변경

        // [중요 3] 5.7 호환성을 위해 Latest 사용
        IncludeOrderVersion = EngineIncludeOrderVersion.Latest;

        ExtraModuleNames.Add("BeScienceUnreal");
    }
}