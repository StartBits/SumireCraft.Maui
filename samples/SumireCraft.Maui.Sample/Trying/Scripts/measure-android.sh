#!/bin/bash
# Usage: measure-android.sh <apk> <out-dir> [runs]
# Starts the sample, opens "Press field", presses "Time thirty of each" and prints what it says.
export MSYS_NO_PATHCONV=1
adb="$(cygpath -u "$ANDROID_HOME")/platform-tools/adb.exe"
app=com.companyname.sumirecraft.maui.sample
apk="$1"; out="$2"; runs="${3:-1}"

dump() { "$adb" shell "uiautomator dump /sdcard/ui.xml >/dev/null 2>&1; cat /sdcard/ui.xml" | sed 's/<node/\n<node/g'; }

# tap <pattern>: presses the middle of the first node whose line matches, trying for ten seconds.
tap() {
  for _ in 1 2 3 4 5 6 7 8 9 10; do
    b=$(dump | grep -E "$1" | head -1 | sed -E 's/.*bounds="\[([0-9]+),([0-9]+)\]\[([0-9]+),([0-9]+)\]".*/\1 \2 \3 \4/')
    if [ -n "$b" ]; then set -- $b; "$adb" shell input tap $((($1 + $3) / 2)) $((($2 + $4) / 2)); return 0; fi
    sleep 1
  done
  echo "not found: $1"; "$adb" exec-out screencap -p > "$out/not-found.png"; return 1
}

if [ -n "$apk" ]; then "$adb" install -r "$apk" || exit 1; fi

for run in $(seq "$runs"); do
  "$adb" shell am force-stop $app
  "$adb" logcat -c -b crash
  "$adb" shell monkey -p $app -c android.intent.category.LAUNCHER 1 >/dev/null 2>&1
  sleep 4
  tap 'class="android.widget.ImageButton"' || exit 1
  sleep 1
  tap 'text="Press field"' || exit 1
  sleep 2
  "$adb" exec-out screencap -p > "$out/android-try-$run.png"
  tap 'text="(Time thirty of each|TIME THIRTY OF EACH)"' || exit 1
  # Nothing is read while it measures: a dump would take time from what is timed.
  sleep 45
  for _ in $(seq 12); do
    said=$(dump | grep -oE 'text="(done|round)[^"]*"')
    case "$said" in *done*) break ;; esac
    if [ -z "$("$adb" shell pidof $app)" ]; then echo "the application stopped"; "$adb" logcat -d -b crash | tail -30; exit 1; fi
    sleep 8
  done
  echo "== run $run"; echo "$said" | sed 's/&#10;/\n/g'
done
