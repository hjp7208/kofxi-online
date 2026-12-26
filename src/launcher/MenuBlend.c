#include <stdint.h>
#include <math.h>

// Coordinates are in the logical 640x480 menu. UV coordinates address a 256x256
// texture. Colors and opacity retain the disc's GS units (128 is unity).
typedef struct { float x,y; uint32_t rgba; float u,v; } Vertex;
static int limit(int value,int high) { return value<0 ? 0 : value>high ? high : value; }
static int channel(uint32_t pixel,int shift) { return (pixel>>shift)&255; }
static int blend(int source,int dest,int alpha) {
    return limit(dest+(((source-dest)*alpha)>>7),255);
}
static float edge(Vertex a,Vertex b,float x,float y) {
    return (b.x-a.x)*(y-a.y)-(b.y-a.y)*(x-a.x);
}
static int included(float e,Vertex a,Vertex b) {
    return e>0 || (e==0 && (a.y>b.y || (a.y==b.y && b.x>a.x)));
}
static int interp(int a,int b,int c,float wb,float wc) {
    return (int)(a+(b-a)*wb+(c-a)*wc);
}
static void triangle(uint32_t *pixels,const uint32_t *texture,Vertex a,Vertex b,Vertex c) {
    float area=edge(a,b,c.x,c.y);
    if(area==0) return;
    if(area<0) { Vertex swap=b; b=c; c=swap; area=-area; }
    float inv=1.0f/area;
    int left=(int)fmaxf(47,ceilf(fminf(a.x,fminf(b.x,c.x))));
    int right=(int)fminf(593,ceilf(fmaxf(a.x,fmaxf(b.x,c.x))));
    int top=(int)fmaxf(47,ceilf(fminf(a.y,fminf(b.y,c.y))));
    int bottom=(int)fminf(433,ceilf(fmaxf(a.y,fmaxf(b.y,c.y))));
    for(int y=top;y<bottom;y++) {
        float ea=edge(b,c,left,y), eb=edge(c,a,left,y), ec=edge(a,b,left,y);
        for(int x=left;x<right;x++,ea+=b.y-c.y,eb+=c.y-a.y,ec+=a.y-b.y) {
            if(!included(ea,b,c)||!included(eb,c,a)||!included(ec,a,b)) continue;
            float wb=eb*inv,wc=ec*inv;
            int u=limit((int)(a.u+(b.u-a.u)*wb+(c.u-a.u)*wc),255);
            int v=limit((int)(a.v+(b.v-a.v)*wb+(c.v-a.v)*wc),255);
            uint32_t tex=texture[v*256+u];
            int va=interp(channel(a.rgba,24),channel(b.rgba,24),channel(c.rgba,24),wb,wc);
            int alpha=limit((va*channel(tex,24))>>7,255);
            if(!alpha) continue;
            uint32_t dst=pixels[y*640+x],out=0xff000000;
            for(int shift=0;shift<24;shift+=8) {
                int vertex=interp(channel(a.rgba,shift),channel(b.rgba,shift),channel(c.rgba,shift),wb,wc);
                int source=limit((vertex*channel(tex,shift))>>7,255);
                out|=(uint32_t)blend(source,channel(dst,shift),alpha)<<shift;
            }
            pixels[y*640+x]=out;
        }
    }
}
__declspec(dllexport) void draw_mesh(uint32_t *pixels,const uint32_t *texture,const Vertex *vertices,int count) {
    for(int i=0;i<count;i+=3) triangle(pixels,texture,vertices[i],vertices[i+1],vertices[i+2]);
}
