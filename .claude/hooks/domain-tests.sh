#!/usr/bin/env bash
# Stop 훅: 커밋하지 않은 4.Domain 변경이 있으면 컴파일하고 EditMode 테스트를 돌린다.
# 컴파일 오류나 실패한 테스트가 있으면 종료 코드 2로 Claude를 멈추지 못하게 한다.

FOOTER="테스트를 고치지 말고 어떤 테스트가 왜 실패했는지 알린다."

# 1. 훅 입력(JSON)을 읽는다. jq 없이 grep으로 필요한 값만 본다.
input=$(cat)

# 2. 이미 Stop 훅 때문에 다시 도는 중이면 같은 실패로 계속 막히지 않게 바로 끝낸다.
if printf '%s' "$input" | grep -Eq '"stop_hook_active"[[:space:]]*:[[:space:]]*true'; then
    exit 0
fi

# 3. 프로젝트 루트로 옮긴다.
cd "${CLAUDE_PROJECT_DIR:-$(git rev-parse --show-toplevel 2>/dev/null || pwd)}" || exit 0

# 4. 커밋하지 않은 변경(스테이징·미스테이징·추적 안 함) 중 4.Domain 파일이 없으면 끝낸다.
if ! git status --porcelain -uall -- Assets/01.Scripts 2>/dev/null | grep -q '/4\.Domain/'; then
    exit 0
fi

# 5. 열려 있는 Editor에서 스크립트를 다시 컴파일한다.
compile_out=$(unity recompile --json --no-banner --non-interactive 2>&1)
compile_code=$?
if [ $compile_code -ne 0 ] \
    || printf '%s' "$compile_out" | grep -Eq '"failed"[[:space:]]*:[[:space:]]*true|"errors"[[:space:]]*:[[:space:]]*[1-9]'; then
    {
        echo "4.Domain 변경 후 컴파일에 실패했습니다 (unity recompile 종료 코드 $compile_code)."
        echo "$compile_out"
        echo
        echo "$FOOTER"
    } >&2
    exit 2
fi

# 6. EditMode 테스트를 돌린다. --json이면 테스트 하나가 한 줄짜리 JSON으로 나온다.
test_out=$(unity command test run --mode editor --json --no-banner --non-interactive 2>&1)
test_code=$?
results=$(printf '%s\n' "$test_out" | grep '^{"fullName"')

# 7. 결과 줄이 하나도 없으면 테스트 실행 자체가 실패한 것으로 본다.
if [ -z "$results" ]; then
    {
        echo "EditMode 테스트 결과를 받지 못했습니다 (unity command test run 종료 코드 $test_code)."
        echo "$test_out"
        echo
        echo "$FOOTER"
    } >&2
    exit 2
fi

# 8. 실패한 테스트만 골라 이름과 메시지를 stderr에 적는다.
failed=$(printf '%s\n' "$results" | grep '"status":"Failed"')
if [ -n "$failed" ]; then
    {
        echo "EditMode 테스트가 실패했습니다."
        # 한 줄 JSON에서 fullName과 message 문자열을 꺼내 이스케이프를 풀어 적는다.
        printf '%s\n' "$failed" | awk '
            function field(key,    p, s, out, i, c, d) {
                p = index($0, "\"" key "\":\"")
                if (p == 0) return "(메시지 없음)"
                s = substr($0, p + length(key) + 4)
                out = ""
                for (i = 1; i <= length(s); i++) {
                    c = substr(s, i, 1)
                    if (c == "\\") {
                        i++
                        d = substr(s, i, 1)
                        if (d == "n") out = out "\n    "
                        else if (d == "t") out = out "\t"
                        else if (d != "r") out = out d
                    }
                    else if (c == "\"") break
                    else out = out c
                }
                return out
            }
            {
                print "- " field("fullName")
                print "    " field("message")
            }'
        echo
        echo "$FOOTER"
    } >&2
    exit 2
fi

# 9. 모두 통과했으면 그대로 끝낸다.
exit 0
