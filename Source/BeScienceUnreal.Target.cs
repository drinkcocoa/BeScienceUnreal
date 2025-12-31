// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;
using System.Collections.Generic;

public class BeScienceUnrealTarget : TargetRules
{
	public BeScienceUnrealTarget(TargetInfo Target) : base(Target)
	{
        Type = TargetType.Game;

        // 1. 빌드 세팅: 일단 V5 유지 (여기서 V6로 올리면 경고가 더 많이 뜹니다)
        DefaultBuildSettings = BuildSettingsVersion.V5;

        // 2. [수정] 5.4가 폐기되었으므로, 선택의 여지 없이 Latest 사용
        IncludeOrderVersion = EngineIncludeOrderVersion.Latest;

        // 3. [필수] 엔진(Strict)과 프로젝트(V5) 설정이 다르므로 Unique 환경 필수 유지
        BuildEnvironment = TargetBuildEnvironment.Unique;

        ExtraModuleNames.Add("BeScienceUnreal");
	}
}
