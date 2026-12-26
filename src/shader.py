from ctypes import CDLL, c_void_p as P,c_char_p as S,c_size_t as Z,c_int as I,string_at
from hashlib import sha256
from pathlib import Path
import sys,subprocess,json
if sys.argv[1]=='child':
 d=CDLL(str(Path(sys.argv[2]).resolve()))
 def api(k,ret,*a):
  g=getattr(d,'shaderc_'+k);g.restype=ret;g.argtypes=a;return g
 c=api('compiler_initialize',P)()
 assert c
 out=[]
 for kind,src in enumerate([b'void main(){gl_Position=vec4(1.0);}',b'layout(location=0) out vec4 c; void main(){c=vec4(0.4,0.3,0.2,1.0);}',b'layout(local_size_x=8) in;void main(){}',b'notshader']):
  src=b'#version 450\n'+src
  r=api('compile_into_spv',P,P,S,Z,I,S,S,P)(c,src,len(src),kind%3,b'check.glsl',b'main',None)
  assert r
  status=api('result_get_compilation_status',I,P)(r)
  assert (status==0)==(kind<3)
  n=api('result_get_length',Z,P)(r)
  b=string_at(api('result_get_bytes',P,P)(r),n) if n else b''
  if kind<3:assert b[:4]==bytes.fromhex('03022307')
  out.append([kind,status,n,sha256(b).hexdigest()])
  api('result_release',None,P)(r)
 api('compiler_release',None,P)(c)
 print(json.dumps(out))
else:
 def test(p):return json.loads(subprocess.check_output([sys.executable,'-B','-I',__file__,'child',p]))
 a,b=map(test,sys.argv[1:3]);assert a==b
 print('shader ok',[(r[1],r[2]) for r in a])
 with open('shader.json','x') as f:json.dump(b,f)