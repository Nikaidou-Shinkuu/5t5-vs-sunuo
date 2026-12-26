// The subset of raylib 5.5 used by the x64 desktop client. Structs follow raylib.h.
using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Night
{
    [StructLayout(LayoutKind.Sequential)]
    struct Vec
    {
        public float x, y;
        public Vec(float x, float y)
        {
            this.x = x;
            this.y = y;
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    struct Rect
    {
        public float x, y, w, h;
        public Rect(float x, float y, float w, float h)
        {
            this.x = x;
            this.y = y;
            this.w = w;
            this.h = h;
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct Col
    {
        public byte r, g, b, a;
        public Col(int hex, int alpha = 255)
        {
            r = (byte)(hex >> 16);
            g = (byte)(hex >> 8);
            b = (byte)hex;
            a = (byte)Math.Max(0, Math.Min(255, alpha));
        }
        public Col Alpha(float opacity)
        {
            Col c = this;
            c.a = (byte)(255 * F.Sat(opacity));
            return c;
        }
        public static implicit operator Col(int hex)
        {
            return new Col(hex);
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    struct Camera
    {
        public V eye, target, up;
        public float fov;
        public int mode;
        public Camera(V from, V to, float lens)
        {
            eye = from;
            target = to;
            up = V.Up;
            fov = lens;
            mode = 0;
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    struct Img
    {
        public IntPtr data;
        public int w, h, mips, format;
        public Img(IntPtr p, int w, int h)
        {
            data = p;
            this.w = w;
            this.h = h;
            mips = 1;
            format = 7;
        }
    }
    [StructLayout(LayoutKind.Sequential)]
    struct Tex
    {
        public uint id; public int w, h, mips, format;
    }
    [StructLayout(LayoutKind.Sequential)]
    struct Target
    {
        public uint id; public Tex tex, depth;
    }
    [StructLayout(LayoutKind.Sequential)]
    struct Shader
    {
        public uint id; public IntPtr locations;
    }
    [StructLayout(LayoutKind.Sequential)]
    struct Mesh
    {
        public int verticesCount, trianglesCount;
        public IntPtr positions, uv, uv2, normals, tangents, colors, indices, animPos, animNorm, boneIds, weights, boneMatrices;
        public int boneCount;
        public uint vao;
        public IntPtr vbo;
    }
    [StructLayout(LayoutKind.Sequential)]
    struct Mat
    {
        public Shader shader; public IntPtr maps; public float a, b, c, d;
    }
    [StructLayout(LayoutKind.Sequential)]
    struct Wave
    {
        public uint frames, sampleRate, bits, channels; public IntPtr data;
    }
    [StructLayout(LayoutKind.Sequential)]
    struct Stream
    {
        public IntPtr buffer, processor; public uint sampleRate, bits, channels;
    }
    [StructLayout(LayoutKind.Sequential)]
    struct Sound
    {
        public Stream stream; public uint frames;
    }
    [StructLayout(LayoutKind.Sequential)]
    struct Music
    {
        public Stream stream; public uint frames; public byte loop; public int type; public IntPtr context;
    }

    static class R
    {
        const string Lib = "raylib.dll";
        const CallingConvention C = CallingConvention.Cdecl;
        public static byte[] Utf(string s)
        {
            return Encoding.UTF8.GetBytes(s + "\0");
        }
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void SetConfigFlags(uint flags);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void SetTraceLogLevel(int level);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void InitWindow(int w, int h, byte[] title);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        [return: MarshalAs(UnmanagedType.I1)]
        public static extern bool WindowShouldClose();
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        [return: MarshalAs(UnmanagedType.I1)]
        public static extern bool IsWindowFocused();
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        [return: MarshalAs(UnmanagedType.I1)]
        public static extern bool IsWindowReady();
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void CloseWindow();
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void SetWindowIcon(Img icon);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void SetWindowMinSize(int w, int h);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void SetWindowSize(int w, int h);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void ToggleBorderlessWindowed();
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void SetExitKey(int key);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void SetTargetFPS(int fps);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern float GetFrameTime();
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern int GetFPS();
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern int GetScreenWidth();
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern int GetScreenHeight();
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern int GetRenderWidth();
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern int GetRenderHeight();
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void DisableCursor();
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void EnableCursor();
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        [return: MarshalAs(UnmanagedType.I1)]
        public static extern bool IsKeyPressed(int code);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        [return: MarshalAs(UnmanagedType.I1)]
        public static extern bool IsKeyDown(int code);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern int GetKeyPressed();
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        [return: MarshalAs(UnmanagedType.I1)]
        public static extern bool IsMouseButtonPressed(int button);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        [return: MarshalAs(UnmanagedType.I1)]
        public static extern bool IsMouseButtonDown(int button);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern Vec GetMousePosition();
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern Vec GetMouseDelta();
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern float GetMouseWheelMove();
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void BeginDrawing();
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void EndDrawing();
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void ClearBackground(Col color);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void BeginMode3D(Camera cam);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void EndMode3D();
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void BeginTextureMode(Target target);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void EndTextureMode();
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern Target LoadRenderTexture(int w, int h);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void UnloadRenderTexture(Target target);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void BeginShaderMode(Shader shader);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void EndShaderMode();
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern Shader LoadShaderFromMemory(string vertex, string fragment);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern int GetShaderLocation(Shader shader, string name);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void SetShaderValue(Shader shader, int location, ref float value, int type);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void SetShaderValue(Shader shader, int location, ref V value, int type);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void UnloadShader(Shader shader);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void DrawRectangleRec(Rect rect, Col color);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void DrawRectangleGradientEx(Rect rect, Col tl, Col bl, Col tr, Col br);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void DrawTriangle(Vec a, Vec b, Vec c, Col color);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void DrawLineEx(Vec a, Vec b, float w, Col color);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void DrawCircleV(Vec p, float r, Col color);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void DrawRing(Vec p, float r1, float r2, float start, float end, int count, Col color);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void DrawTexturePro(Tex tex, Rect src, Rect dst, Vec origin, float rot, Col color);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern Tex LoadTextureFromImage(Img image);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void UnloadTexture(Tex tex);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void UpdateTextureRec(Tex tex, Rect dest, IntPtr mem);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void SetTextureFilter(Tex tex, int type);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern IntPtr rlReadScreenPixels(int width, int height);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void UnloadImage(Img image);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern IntPtr ExportImageToMemory(Img image, string extension, out int length);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern IntPtr MemAlloc(uint size);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void MemFree(IntPtr mem);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void UploadMesh(ref Mesh mesh, byte dynamic);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void UnloadMesh(Mesh mesh);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern Mat LoadMaterialDefault();
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void UnloadMaterial(Mat material);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void DrawMesh(Mesh mesh, Mat mat, M transform);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void DrawSphereEx(V center, float radius, int rings, int slices, Col tint);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void rlEnableBackfaceCulling();
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void rlDisableBackfaceCulling();
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void rlDisableDepthMask();
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void rlEnableDepthMask();
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void rlDrawRenderBatchActive();
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void rlBegin(int mode);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void rlEnd();
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void rlColor4ub(byte r, byte g, byte b, byte a);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void rlVertex3f(float x, float y, float z);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void InitAudioDevice();
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        [return: MarshalAs(UnmanagedType.I1)]
        public static extern bool IsAudioDeviceReady();
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void CloseAudioDevice();
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern Sound LoadSoundFromWave(Wave wave);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        [return: MarshalAs(UnmanagedType.I1)]
        public static extern bool IsSoundValid(Sound sound);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void PlaySound(Sound sound);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void SetSoundVolume(Sound sound, float vol);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void SetSoundPitch(Sound sound, float pitch);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void UnloadSound(Sound sound);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern Music LoadMusicStreamFromMemory(string extension, IntPtr data, int size);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        [return: MarshalAs(UnmanagedType.I1)]
        public static extern bool IsMusicValid(Music music);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void PlayMusicStream(Music music);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void StopMusicStream(Music music);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void UpdateMusicStream(Music music);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void SetMusicVolume(Music music, float volume);
        [DllImport(Lib, CallingConvention = C, ExactSpelling = true)]
        public static extern void UnloadMusicStream(Music music);
    }
}
